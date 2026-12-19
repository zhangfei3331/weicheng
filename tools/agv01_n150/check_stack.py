import json, os, pty, select, shutil, signal, subprocess, time
from pathlib import Path
import rclpy
from common.msg import Fault, Control
from nav_msgs.msg import Odometry
from std_msgs.msg import String
from audit_agv01_feedback import crc16

root = Path('/star')
assert not any(root.iterdir())
assert any(x.split()[1:3] == ['/star', 'tmpfs'] for x in Path('/proc/mounts').read_text().splitlines())
repo = Path('/workspace/star/star-core')
shutil.copytree(repo/'modules/hera_bringup/runtime/agv01', root, dirs_exist_ok=True)
for name in ('log','map','bag'): (root/name).mkdir(exist_ok=True)
shutil.copyfile(repo/'modules/simulation/map/map_company_250717.xodr', root/'map/map.xodr')
master, slave = pty.openpty()
cfg = json.loads((root/'config/chassis.json').read_text())
cfg.update(serial_port=os.ttyname(slave), work_mode='monitor')
(root/'config/chassis.json').write_text(json.dumps(cfg))
rclpy.init()
node = rclpy.create_node('hera_stack_probe')
states, feedback = [], []
node.create_subscription(Fault, '/monitor/fault_send', lambda m: states.append((time.monotonic(),m.should_stop)), 100)
node.create_subscription(Control, '/chassis/control_feedback', lambda m: feedback.append(time.monotonic()), 100)
status = node.create_publisher(String, '/localization/status', 10)
pose = node.create_publisher(Odometry, '/localization/show_pose', 10)
fault = node.create_publisher(Fault, '/monitor/fault_recv', 10)
procs=[]
logs=[]
def pump(seconds, serial=True, localization=True, injected=False):
    end=time.monotonic()+seconds
    while time.monotonic()<end:
        for proc in procs: assert proc.poll() is None, proc.returncode
        if serial:
            pump.seq+=1
            raw=bytearray(67); raw[0]=170; raw[63:67]=pump.seq.to_bytes(4,'big')
            os.write(master, raw+crc16(raw).to_bytes(2,'big')+b'\x55')
        if localization:
            status.publish(String(data='{"status":"success"}'))
            p=Odometry(); p.header.stamp=node.get_clock().now().to_msg(); p.header.frame_id='map'; p.pose.pose.orientation.w=1.; pose.publish(p)
        fault.publish(Fault(from_node='test_fault', should_stop=injected, stop_reason='injected' if injected else ''))
        rclpy.spin_once(node, timeout_sec=.01)
        assert not select.select([master],[],[],0)[0], 'unexpected serial TX'
pump.seq=0
try:
    for package,exe,extra in [('chassis','chassis_node',[]),('monitor','monitor_node',['--ros-args','-p','use_kinematics_sim:=true']),('planning','planning_node',['--ros-args','-p','expected_robot_type:=agv01'])]:
        log=open('/out/'+package+'.log','w'); logs.append(log)
        procs.append(subprocess.Popen(['ros2','run',package,exe]+extra,stdout=log,stderr=subprocess.STDOUT,start_new_session=True))
    pump(10)
    assert feedback and states
    print('steady',len(feedback),len(states),states[-1],flush=True)
    pump(2,injected=True); assert states[-1][1]; print('PASS injected fault reaches monitor',flush=True)
    pump(2); print('recovery',states[-1],flush=True)
    pump(2,serial=False); assert states[-1][1]; print('PASS MCU timeout reaches monitor',flush=True)
    pump(2)
    pump(2,localization=False); print('localization silent 2s should_stop=',states[-1][1],flush=True)
    print('PASS processes alive, chassis feedback, monitor propagation, zero TX',flush=True)
finally:
    for p in procs:
        if p.poll() is None: os.killpg(p.pid,signal.SIGINT)
    for p in procs:
        try: p.wait(timeout=10)
        except subprocess.TimeoutExpired: os.killpg(p.pid,signal.SIGKILL);p.wait()
    for log in logs: log.close()
    node.destroy_node();rclpy.shutdown();os.close(master);os.close(slave)
