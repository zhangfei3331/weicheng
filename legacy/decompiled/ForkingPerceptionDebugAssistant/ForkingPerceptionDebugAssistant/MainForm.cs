using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;

namespace ForkingPerceptionDebugAssistant;

public class MainForm : Form
{
	private int safetyChannel = -1;

	private bool runing;

	private bool realtime_thread;

	private bool static_Thread;

	private const int HOLE_LEN = 10;

	private const int PALLET_LEN = 10;

	private const int ARR_LEN = 20;

	private const int ARG_LEN = 50;

	private Thread m_realtime_thread;

	private Thread m_static_Thread;

	private int m_debugframeIndex;

	private int m_frameIndex;

	private bool m_isFrom_Realtime;

	private bool m_isStart;

	private int m_displayInterval;

	private string m_filePath;

	private int m_cardID;

	private int m_safety_ret;

	private MODE m_workMode;

	private AGVParam m_agv_param;

	private Dictionary<int, string> m_errorCode_dir = new Dictionary<int, string>();

	private StreamReader m_sr;

	private CheckResult m_ret;

	private ManualResetEvent m_mre;

	private string m_errorCodeXmlPath = Path.Combine(Directory.GetCurrentDirectory(), "config\\ErrorCode.config");

	private Stopwatch m_watch = new Stopwatch();

	private IContainer components;

	private MenuStrip menu;

	private ToolStripMenuItem ToolStripMenuItem;

	private GroupBox groupBox_dataFrom;

	private RadioButton radioBut_staitic;

	private TextBox txtBox_filepath;

	private Button but_scanfile;

	private Label label2;

	private Button but_next;

	private Button but_start;

	private Label label3;

	private ComboBox comBox_workmode;

	private GroupBox groupBox2;

	private Label label12;

	private Label lab_deg;

	private Label lab_dist;

	private Label label9;

	private Label lab_y;

	private Label label7;

	private Label lab_x;

	private Label label5;

	private Label lab_state;

	private Label lab_prompts;

	private Label label1;

	private ComboBox comBox_cardID;

	private Label label4;

	private ComboBox comBox_play_interval;

	private RadioButton radioBut_ethernet;

	private TextBox txtBox_frameIndex;

	private Label label13;

	private TextBox txtBox_CheckResult;

	private Button but_stop;

	private Label lab_z;

	private Label label14;

	private Label lab_errorcode;

	private Label lab_en;

	private Label labSpaceCheckDIs;

	private TextBox txtSpaceCheckDis;

	private Label label6;

	private Label safety_check_result;

	private ComboBox comBoxSafeChannel;

	private Button btnSafeCheck;

	public MainForm()
	{
		InitializeComponent();
	}

	private void ParamsSettingMenuItem_Click(object sender, EventArgs e)
	{
		((Control)new ParameterSetting()).Show();
	}

	private void but_scanfile_Click(object sender, EventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between I4 and Unknown
		string fullName = new DirectoryInfo(Application.StartupPath).FullName;
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).InitialDirectory = fullName;
		if (1 == (int)((CommonDialog)val).ShowDialog())
		{
			((Control)txtBox_filepath).Text = ((FileDialog)val).FileName;
		}
	}

	private void MainForm_Load(object sender, EventArgs e)
	{
		((Control)this).Width = 640;
		((Control)this).Height = 480;
		radioBut_staitic.Checked = true;
		((TextBoxBase)txtBox_filepath).ReadOnly = true;
		comBox_workmode.Items.Add((object)"横梁检测");
		comBox_workmode.Items.Add((object)"取货检测");
		comBox_workmode.Items.Add((object)"空间检测");
		comBox_workmode.Items.Add((object)"料架检测");
		comBox_workmode.Items.Add((object)"扫描卡板位姿和高度");
		comBox_workmode.Items.Add((object)"扫描反光板");
		comBox_workmode.Items.Add((object)"扫描物料高度");
		comBox_workmode.Items.Add((object)"扫描横梁距离");
		comBox_workmode.Items.Add((object)"扫描横梁高度");
		comBox_workmode.Items.Add((object)"扫描放货空间");
		comBox_workmode.Items.Add((object)"抛出错误日志");
		comBox_workmode.Items.Add((object)"箱式货车实时检测");
		((ListControl)comBox_workmode).SelectedIndex = 1;
		comBox_play_interval.Items.Add((object)20);
		comBox_play_interval.Items.Add((object)50);
		comBox_play_interval.Items.Add((object)100);
		comBox_play_interval.Items.Add((object)200);
		comBox_play_interval.Items.Add((object)500);
		comBox_play_interval.Items.Add((object)1000);
		comBox_play_interval.Items.Add((object)2000);
		comBox_play_interval.Items.Add((object)5000);
		comBox_play_interval.Items.Add((object)10000);
		((ListControl)comBox_play_interval).SelectedIndex = 0;
		((Control)but_next).Enabled = false;
		((Control)but_stop).Enabled = false;
		comBox_cardID.Items.Add((object)"-1");
		comBox_cardID.Items.Add((object)"0");
		comBox_cardID.Items.Add((object)"1");
		comBox_cardID.Items.Add((object)"2");
		comBox_cardID.Items.Add((object)"3");
		comBox_cardID.Items.Add((object)"4");
		comBox_cardID.Items.Add((object)"5");
		((ListControl)comBox_cardID).SelectedIndex = 0;
		comBoxSafeChannel.Items.Add((object)(-1));
		comBoxSafeChannel.Items.Add((object)0);
		comBoxSafeChannel.Items.Add((object)1);
		comBoxSafeChannel.Items.Add((object)2);
		((ListControl)comBoxSafeChannel).SelectedIndex = 0;
		((Control)lab_prompts).Text = "";
		m_isStart = false;
		m_isFrom_Realtime = false;
		m_frameIndex = 0;
		m_sr = null;
		((TextBoxBase)txtBox_CheckResult).WordWrap = false;
		((TextBoxBase)txtBox_CheckResult).Multiline = true;
		txtBox_CheckResult.ScrollBars = (ScrollBars)3;
		m_agv_param.fork_length = 930f;
		m_agv_param.pallet_height_difference = 140f;
		m_agv_param.both_fork_dist = 500f;
		m_agv_param.fork_thickness = 40f;
		m_agv_param.fork_width = 100f;
		getErrorCode();
		int num = ForkingPerception.LoadParameters(m_agv_param);
		if (num > 0)
		{
			((Control)lab_prompts).Text = num + ":" + m_errorCode_dir[num];
		}
		((Control)labSpaceCheckDIs).Hide();
		((Control)txtSpaceCheckDis).Hide();
		((Control)label6).Hide();
		((Control)txtSpaceCheckDis).Text = 0.ToString();
	}

	public void getErrorCode()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		XmlDocument val = new XmlDocument();
		if (!File.Exists(m_errorCodeXmlPath))
		{
			((Control)lab_prompts).Text = m_errorCodeXmlPath + "文件不存在";
			return;
		}
		XmlReaderSettings val2 = new XmlReaderSettings();
		try
		{
			XmlReader val3 = XmlReader.Create(m_errorCodeXmlPath, val2);
			val.Load(val3);
			val3.Close();
		}
		catch (Exception ex)
		{
			((Control)lab_prompts).Text = ex.ToString();
			return;
		}
		_ = val.DocumentElement;
		foreach (XmlNode item in val.GetElementsByTagName("Module"))
		{
			XmlNode val4 = item;
			if (((XmlNode)val4.Attributes["ModuleCode"]).Value != "Sensing")
			{
				continue;
			}
			foreach (XmlNode item2 in val4)
			{
				XmlNode val5 = item2;
				if ((int)val5.NodeType != 8)
				{
					string value = ((XmlNode)val5.Attributes["ErrorCode"]).Value;
					string value2 = ((XmlNode)val5.Attributes["Information"]).Value;
					int key = Convert.ToInt32(value, 16);
					m_errorCode_dir.Add(key, value2);
				}
			}
		}
	}

	public unsafe bool sendStaticSensordata(ref StreamReader sr, int cardID)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		if (sr.EndOfStream)
		{
			return false;
		}
		short num = Convert.ToInt16(sr.ReadLine());
		Pose2D* ptr = stackalloc Pose2D[(int)num];
		string[] array;
		for (int i = 0; i < num; i++)
		{
			array = sr.ReadLine().Split(new char[1] { ' ' });
			ptr[i].th = (float)Convert.ToDouble(array[0]);
			ptr[i].dist = (int)Convert.ToDouble(array[1]);
			ptr[i].intensity = (int)Convert.ToDouble(array[2]);
		}
		SensorData sensordata = default(SensorData);
		sensordata.laserPotsSize = num;
		LaserData laserData = default(LaserData);
		laserData.laserPotsSize = num;
		array = sr.ReadLine().Split(new char[1] { ' ' });
		sensordata.odom.x = Convert.ToDouble(array[0]);
		sensordata.odom.y = Convert.ToDouble(array[1]);
		sensordata.odom.th = Convert.ToDouble(array[2]);
		array = sr.ReadLine().Split(new char[1] { ' ' });
		sensordata.fork_X_Value = (float)Convert.ToDouble(array[0]);
		sensordata.fork_Y_Value = (float)Convert.ToDouble(array[1]);
		sensordata.fork_Z_Value = (float)Convert.ToDouble(array[2]);
		sensordata.reserve = 0;
		sensordata.checkDist = 0;
		if (((ListControl)comBox_workmode).SelectedIndex == 2)
		{
			try
			{
				sensordata.checkDist = Convert.ToInt16(((Control)txtSpaceCheckDis).Text);
			}
			catch (Exception)
			{
				MessageBox.Show("空间检测距离格式输入错误！,请重新输入！");
			}
		}
		sensordata.laser = ptr;
		sensordata.time = 0L;
		laserData.laser = ptr;
		m_safety_ret = ForkingPerception.sendDataForSafetyCheck(safetyChannel);
		if (m_safety_ret == 3)
		{
			((Control)safety_check_result).Text = "Safety";
		}
		else if (m_safety_ret == 0)
		{
			((Control)safety_check_result).Text = "Close";
		}
		else if (m_safety_ret == 1)
		{
			((Control)safety_check_result).Text = "Medium";
		}
		else if (m_safety_ret == 2)
		{
			((Control)safety_check_result).Text = "Far";
		}
		checked
		{
			if (m_workMode == MODE.MS_DETECT_DOUBLE_REFLECT || m_workMode == MODE.MS_DETECT_CARD || m_workMode == MODE.MS_DETECT_GOODS_HEIGHT || m_workMode == MODE.MS_DETECT_ACROSS_DISTANCE || m_workMode == MODE.MS_DETECT_SPACE)
			{
				int arr_len = 20;
				int arg_len = 50;
				byte* arr = stackalloc byte[20];
				Argument* args = stackalloc Argument[50];
				m_ret.hole_size = 10;
				int* holes = stackalloc int[10];
				m_ret.holes = holes;
				m_ret.pallet_size = 10;
				int* pallets = stackalloc int[10];
				m_ret.pallets = pallets;
				ForkingPerception.sendDataForMoveScan(sensordata, ref m_ret, -1, arr, ref arr_len, args, ref arg_len);
			}
			else
			{
				_ = 20u;
				_ = (nuint)50u * unchecked((nuint)sizeof(Argument));
				m_ret.hole_size = 10;
				int* holes2 = stackalloc int[10];
				m_ret.holes = holes2;
				m_ret.pallet_size = 10;
				int* pallets2 = stackalloc int[10];
				m_ret.pallets = pallets2;
				ForkingPerception.sendData(sensordata, ref m_ret, cardID);
			}
			return true;
		}
	}

	private unsafe void ShowResult(long time)
	{
		string text = m_frameIndex.ToString().PadRight(3, ' ');
		string text2 = m_ret.state.ToString().PadRight(16, ' ');
		string text3 = m_ret.cardID.ToString().PadRight(3, ' ');
		string text4 = time.ToString().PadLeft(3, ' ');
		m_ret.angle = (float)((double)(m_ret.angle * 180f) / 3.14159);
		string text5 = m_ret.angle.ToString("f2").PadLeft(5, ' ');
		string text6 = m_ret.goal.x.ToString("f2").PadLeft(8, ' ');
		string text7 = m_ret.goal.y.ToString("f2").PadLeft(8, ' ');
		m_ret.goal.th = (float)((double)(m_ret.goal.th * 180f) / 3.14159);
		string text8 = m_ret.goal.th.ToString("f2").PadLeft(8, ' ');
		string text9 = m_ret.goal.dist.ToString().PadLeft(6, ' ');
		string text10 = m_ret.nearPose.x.ToString("f2").PadLeft(8, ' ');
		string text11 = m_ret.nearPose.y.ToString("f2").PadLeft(8, ' ');
		m_ret.nearPose.th = (float)((double)(m_ret.nearPose.th * 180f) / 3.14159);
		string text12 = m_ret.nearPose.th.ToString("f2").PadLeft(5, ' ');
		string text13 = m_ret.nearPose.dist.ToString().PadLeft(6, ' ');
		string ret_str = "i: " + text + " t:" + text4 + "ms | " + ((1 == m_safety_ret) ? "unsafe " : "safety ") + text2 + " ID:" + text3 + "angle: " + text5 + "| goal: " + text6 + text7 + text8 + text9 + "| nearPose: " + text10 + text11 + text12 + text13;
		string text14 = "";
		if (m_ret.cardID >= 0 && m_ret.pallet_size > 0 && m_ret.hole_size > 0)
		{
			if (m_ret.pallet_size > m_ret.hole_size)
			{
				text14 += *m_ret.pallets;
				for (int i = 1; i < m_ret.pallet_size; i++)
				{
					text14 = text14 + "," + m_ret.holes[i - 1] + "," + m_ret.pallets[i];
				}
			}
			else
			{
				text14 = m_ret.holes->ToString();
				for (int j = 1; j < m_ret.pallet_size; j++)
				{
					text14 = text14 + "," + m_ret.pallets[j - 1] + "," + m_ret.holes[j];
				}
			}
			ret_str = ret_str + "| " + text14;
		}
		ret_str += "\r\n";
		try
		{
			((Control)this).Invoke((Delegate)(Action)delegate
			{
				if (this != null)
				{
					((TextBoxBase)txtBox_CheckResult).AppendText(ret_str);
					((TextBoxBase)txtBox_CheckResult).ScrollToCaret();
					((Control)lab_errorcode).Text = "0x" + Convert.ToInt32(m_ret.state).ToString("X8");
					show_chinese_result(((Control)lab_errorcode).Text);
					((Control)lab_x).Text = m_ret.goal.x.ToString("f0");
					((Control)lab_y).Text = m_ret.goal.y.ToString("f0");
					((Control)lab_z).Text = m_ret.height.ToString("f0");
					((Control)lab_deg).Text = m_ret.goal.th.ToString("f1");
					((Control)lab_dist).Text = m_ret.nearPose.dist.ToString();
				}
			}, (object[])null);
		}
		catch
		{
		}
	}

	private void get_information()
	{
		m_cardID = Convert.ToInt32(((Control)comBox_cardID).Text);
		m_displayInterval = Convert.ToInt32(((Control)comBox_play_interval).Text);
		if (radioBut_staitic.Checked)
		{
			m_isFrom_Realtime = false;
		}
		else
		{
			m_isFrom_Realtime = true;
		}
		m_filePath = ((Control)txtBox_filepath).Text;
		if (Regex.IsMatch(((Control)txtBox_frameIndex).Text.Trim(), "^\\d+$"))
		{
			m_debugframeIndex = Convert.ToInt32(((Control)txtBox_frameIndex).Text);
		}
		else
		{
			m_debugframeIndex = -1;
		}
		switch (((ListControl)comBox_workmode).SelectedIndex)
		{
		case 0:
			m_workMode = MODE.DETECT_ACROSS;
			break;
		case 1:
			m_workMode = MODE.DETECT_CARD;
			break;
		case 2:
			m_workMode = MODE.DETECT_SPACE;
			break;
		case 3:
			m_workMode = MODE.DETECT_MATERAIL_RACK;
			break;
		case 4:
			m_workMode = MODE.MS_DETECT_CARD;
			break;
		case 5:
			m_workMode = MODE.MS_DETECT_DOUBLE_REFLECT;
			break;
		case 6:
			m_workMode = MODE.MS_DETECT_GOODS_HEIGHT;
			break;
		case 7:
			m_workMode = MODE.MS_DETECT_ACROSS_DISTANCE;
			break;
		case 8:
			m_workMode = MODE.MS_DETECT_ACROSS_HEIGHT;
			break;
		case 9:
			m_workMode = MODE.MS_DETECT_SPACE;
			break;
		case 10:
			m_workMode = MODE.ERROR_LOG;
			break;
		case 11:
			m_workMode = MODE.DETECT_VAN;
			break;
		default:
			m_workMode = MODE.IDLE;
			break;
		}
	}

	private void realTimeDataLoop()
	{
		m_isStart = true;
		((Control)this).Invoke((Delegate)(Action)delegate
		{
			((Control)but_start).Enabled = false;
			((Control)but_next).Enabled = false;
			((Control)but_stop).Enabled = true;
			((Control)but_start).Text = "暂停";
			((Control)but_start).Refresh();
		}, (object[])null);
		while (runing)
		{
			if (!m_isStart)
			{
				m_mre = new ManualResetEvent(initialState: false);
				m_mre.WaitOne();
			}
			SendDataToPerception();
			m_watch.Stop();
			int num = Convert.ToInt32(m_watch.ElapsedMilliseconds);
			ShowResult(num);
			Thread.Sleep((m_displayInterval - num > 0) ? (m_displayInterval - num) : 0);
			if (m_frameIndex == m_debugframeIndex)
			{
				((Control)this).Invoke((Delegate)(Action)delegate
				{
					((Control)but_next).Enabled = true;
					((Control)but_stop).Enabled = true;
					((Control)but_start).Text = "继续";
					((Control)but_start).Refresh();
				}, (object[])null);
				m_mre = new ManualResetEvent(initialState: false);
				m_mre.WaitOne();
			}
			m_frameIndex++;
		}
	}

	private unsafe void SendDataToPerception()
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		m_ret.goal.x = 0f;
		m_ret.goal.y = 0f;
		m_ret.goal.th = 0f;
		m_ret.goal.dist = 0;
		m_ret.nearPose.x = 0f;
		m_ret.nearPose.y = 0f;
		m_ret.nearPose.th = 0f;
		m_ret.nearPose.dist = 0;
		m_ret.angle = 0f;
		m_ret.state = STATE.Idile;
		LaserData laserData = default(LaserData);
		laserData.laserPotsSize = 0;
		laserData.laser = null;
		SensorData sensordata = default(SensorData);
		sensordata.odom.x = 0.0;
		sensordata.odom.y = 0.0;
		sensordata.odom.th = 0.0;
		sensordata.fork_X_Value = 0f;
		sensordata.fork_Y_Value = 0f;
		sensordata.fork_Z_Value = 0f;
		sensordata.checkDist = 0;
		if (((ListControl)comBox_workmode).SelectedIndex == 2)
		{
			try
			{
				sensordata.checkDist = Convert.ToInt16(((Control)txtSpaceCheckDis).Text);
			}
			catch (Exception)
			{
				MessageBox.Show("空间检测距离格式输入错误！,请重新输入！");
			}
		}
		sensordata.time = 0L;
		sensordata.laserPotsSize = 0;
		sensordata.laser = null;
		sensordata.reserve = 0;
		m_watch.Reset();
		m_watch.Start();
		m_safety_ret = ForkingPerception.sendDataForSafetyCheck(safetyChannel);
		if (m_safety_ret == 3)
		{
			((Control)safety_check_result).Text = "Safety";
		}
		else if (m_safety_ret == 0)
		{
			((Control)safety_check_result).Text = "Close";
		}
		else if (m_safety_ret == 1)
		{
			((Control)safety_check_result).Text = "Medium";
		}
		else if (m_safety_ret == 2)
		{
			((Control)safety_check_result).Text = "Far";
		}
		if (m_workMode == MODE.MS_DETECT_DOUBLE_REFLECT || m_workMode == MODE.MS_DETECT_CARD || m_workMode == MODE.MS_DETECT_GOODS_HEIGHT || m_workMode == MODE.MS_DETECT_ACROSS_DISTANCE || m_workMode == MODE.MS_DETECT_SPACE)
		{
			int arr_len = 20;
			int arg_len = 50;
			byte* arr = stackalloc byte[20];
			Argument* args = stackalloc Argument[50];
			m_ret.hole_size = 10;
			int* holes = stackalloc int[10];
			m_ret.holes = holes;
			m_ret.pallet_size = 10;
			int* pallets = stackalloc int[10];
			m_ret.pallets = pallets;
			ForkingPerception.sendDataForMoveScan(sensordata, ref m_ret, -1, arr, ref arr_len, args, ref arg_len);
		}
		else
		{
			m_ret.hole_size = 10;
			int* holes2 = stackalloc int[10];
			m_ret.holes = holes2;
			m_ret.pallet_size = 10;
			int* pallets2 = stackalloc int[10];
			m_ret.pallets = pallets2;
			ForkingPerception.sendData(sensordata, ref m_ret, m_cardID);
		}
	}

	private void staticDataLoop()
	{
		if ("" == m_filePath)
		{
			((Control)this).Invoke((Delegate)(Action)delegate
			{
				((Control)lab_prompts).Text = "请选择测试文件!";
				((Control)lab_prompts).ForeColor = Color.Red;
			}, (object[])null);
			return;
		}
		if (!File.Exists(m_filePath))
		{
			((Control)this).Invoke((Delegate)(Action)delegate
			{
				((Control)lab_prompts).Text = "文件不存在!";
				((Control)lab_prompts).ForeColor = Color.Red;
			}, (object[])null);
			return;
		}
		m_sr = new StreamReader(m_filePath);
		m_isStart = true;
		((Control)this).Invoke((Delegate)(Action)delegate
		{
			((Control)lab_prompts).Text = "";
			((Control)but_start).Text = "暂停";
			((Control)but_start).Refresh();
		}, (object[])null);
		while (runing)
		{
			if (!m_isStart)
			{
				m_mre = new ManualResetEvent(initialState: false);
				m_mre.WaitOne();
			}
			m_ret.goal.x = 0f;
			m_ret.goal.y = 0f;
			m_ret.goal.th = 0f;
			m_ret.goal.dist = 0;
			m_ret.nearPose.x = 0f;
			m_ret.nearPose.y = 0f;
			m_ret.nearPose.th = 0f;
			m_ret.nearPose.dist = 0;
			m_ret.angle = 0f;
			m_ret.state = STATE.Idile;
			m_watch.Reset();
			m_watch.Start();
			if (!sendStaticSensordata(ref m_sr, m_cardID))
			{
				((Control)this).Invoke((Delegate)(Action)delegate
				{
					((Control)but_next).Enabled = false;
					((Control)but_start).Text = "开始";
					((Control)but_start).Refresh();
				}, (object[])null);
				break;
			}
			m_watch.Stop();
			int num = Convert.ToInt32(m_watch.ElapsedMilliseconds);
			ShowResult(num);
			Thread.Sleep((m_displayInterval - num > 0) ? (m_displayInterval - num) : 0);
			if (m_frameIndex == m_debugframeIndex)
			{
				((Control)this).Invoke((Delegate)(Action)delegate
				{
					((Control)but_next).Enabled = true;
					((Control)but_stop).Enabled = true;
					((Control)but_start).Text = "继续";
					((Control)but_start).Refresh();
				}, (object[])null);
				m_mre = new ManualResetEvent(initialState: false);
				m_mre.WaitOne();
			}
			m_frameIndex++;
		}
	}

	private void but_start_Click(object sender, EventArgs e)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		runing = true;
		get_information();
		switch (((Control)but_start).Text)
		{
		case "开始":
			((TextBoxBase)txtBox_CheckResult).Clear();
			m_frameIndex = 0;
			if (!ForkingPerception.config(0))
			{
				MessageBox.Show("ForkingPerception config error!");
				Thread.Sleep(5000);
				return;
			}
			switch (((ListControl)comBox_workmode).SelectedIndex)
			{
			case 4:
				if (!ForkingPerception.moveAndScanConfig(MODE.MS_DETECT_CARD, 2260f))
				{
					MessageBox.Show("ForkingPerception config error!");
					Thread.Sleep(5000);
					return;
				}
				break;
			case 7:
				if (!ForkingPerception.moveAndScanConfig(MODE.MS_DETECT_ACROSS_DISTANCE, 3780f))
				{
					MessageBox.Show("ForkingPerception config error!");
					Thread.Sleep(5000);
					return;
				}
				break;
			case 8:
				if (!ForkingPerception.moveAndScanConfig(MODE.MS_DETECT_ACROSS_HEIGHT, 3780f))
				{
					MessageBox.Show("ForkingPerception config error!");
					Thread.Sleep(5000);
					return;
				}
				break;
			case 9:
				if (!ForkingPerception.moveAndScanConfig(MODE.MS_DETECT_SPACE, 370f))
				{
					MessageBox.Show("ForkingPerception config error!");
					Thread.Sleep(5000);
					return;
				}
				break;
			default:
				if (!ForkingPerception.config((int)m_workMode))
				{
					MessageBox.Show("ForkingPerception config error!");
					Thread.Sleep(5000);
					return;
				}
				break;
			}
			((Control)but_stop).Enabled = false;
			((Control)but_next).Enabled = false;
			if (m_isFrom_Realtime)
			{
				m_realtime_thread = new Thread(realTimeTransfer);
				m_realtime_thread.Start();
				realtime_thread = true;
			}
			else
			{
				m_static_Thread = new Thread(staticTransfer);
				m_static_Thread.Start();
				static_Thread = true;
			}
			break;
		case "暂停":
			((Control)but_stop).Enabled = true;
			((Control)but_next).Enabled = true;
			m_isStart = false;
			((Control)but_start).Text = "继续";
			((Control)but_start).Refresh();
			break;
		case "继续":
			((Control)but_next).Enabled = false;
			m_isStart = true;
			((Control)but_start).Text = "暂停";
			((Control)but_start).Refresh();
			break;
		}
		((Control)but_start).Refresh();
	}

	public void staticTransfer()
	{
		staticDataLoop();
	}

	public void realTimeTransfer()
	{
		realTimeDataLoop();
	}

	private void radioBut_staitic_CheckedChanged(object sender, EventArgs e)
	{
		((Control)txtBox_filepath).Enabled = true;
		((Control)but_scanfile).Enabled = true;
	}

	private void radioBut_incontinue_CheckedChanged(object sender, EventArgs e)
	{
		((Control)comBox_play_interval).Enabled = false;
		((Control)txtBox_frameIndex).Enabled = false;
	}

	private void radioBut_continue_CheckedChanged(object sender, EventArgs e)
	{
		((Control)comBox_play_interval).Enabled = true;
		((Control)txtBox_frameIndex).Enabled = true;
	}

	private void radioBut_ethernet_CheckedChanged(object sender, EventArgs e)
	{
		((Control)txtBox_filepath).Enabled = false;
		((Control)but_scanfile).Enabled = false;
	}

	private void but_next_Click(object sender, EventArgs e)
	{
		m_ret.goal.x = 0f;
		m_ret.goal.y = 0f;
		m_ret.goal.th = 0f;
		m_ret.goal.dist = 0;
		m_ret.nearPose.x = 0f;
		m_ret.nearPose.y = 0f;
		m_ret.nearPose.th = 0f;
		m_ret.nearPose.dist = 0;
		m_ret.angle = 0f;
		m_ret.state = STATE.Idile;
		m_watch.Reset();
		m_watch.Start();
		if (m_sr != null && sendStaticSensordata(ref m_sr, m_cardID))
		{
			m_watch.Stop();
			int num = Convert.ToInt32(m_watch.ElapsedMilliseconds);
			ShowResult(num);
			m_frameIndex++;
		}
	}

	private void but_stop_Click(object sender, EventArgs e)
	{
		if (radioBut_staitic.Checked)
		{
			runing = false;
			Thread.Sleep(50);
			m_static_Thread.Abort();
			Thread.Sleep(10);
			if (m_sr.EndOfStream)
			{
				m_sr.Close();
			}
			static_Thread = false;
		}
		else
		{
			runing = false;
			Thread.Sleep(50);
			m_realtime_thread.Abort();
			Thread.Sleep(10);
			realtime_thread = false;
			((Control)lab_prompts).Text = "stop scan";
		}
		((Control)but_start).Text = "开始";
		((Control)but_start).Refresh();
		((Control)but_start).Enabled = true;
		((Control)but_stop).Enabled = false;
		((Control)but_next).Enabled = false;
	}

	private void show_chinese_result(string errorcode)
	{
		switch (errorcode)
		{
		case "0x07300100":
			((Control)lab_state).Text = "感知激光故障";
			((Control)lab_en).Text = "EquipmentFailure";
			break;
		case "0x07200101":
			((Control)lab_state).Text = "感知激光设备连接短时间中断";
			((Control)lab_en).Text = "ConnectionInterruption";
			break;
		case "0x07300102":
			((Control)lab_state).Text = "感知激光设备失去连接";
			((Control)lab_en).Text = "ConnectionLose";
			break;
		case "0x07200103":
			((Control)lab_state).Text = "感知激光关闭";
			((Control)lab_en).Text = "EquipmentClose";
			break;
		case "0x07300200":
			((Control)lab_state).Text = "检测参数加载异常";
			((Control)lab_en).Text = "PerceptionParametricError";
			break;
		case "0x07200201":
			((Control)lab_state).Text = "叉臂感知模块接收到异常数据";
			((Control)lab_en).Text = "ReceivedAbnormalData";
			break;
		case "0x07300202":
			((Control)lab_state).Text = "卡板参数加载异常";
			((Control)lab_en).Text = "CardsParametricError";
			break;
		case "0x07200203":
			((Control)lab_state).Text = "叉臂感知模块参数文件不存在";
			((Control)lab_en).Text = "PerceptionFileNotExist";
			break;
		case "0x07200300":
			((Control)lab_state).Text = "检测到托盘角度超过预设范围";
			((Control)lab_en).Text = "AngleBeyondRange";
			break;
		case "0x07200301":
			((Control)lab_state).Text = "检测结果与理论高度偏差过大";
			((Control)lab_en).Text = "DeviationTheoreticalHeight";
			break;
		case "0x07200302":
			((Control)lab_state).Text = "没有检测到托盘";
			((Control)lab_en).Text = " NoCardDetected";
			break;
		case "0x07200303":
			((Control)lab_state).Text = "没有检测到货架横梁";
			((Control)lab_en).Text = "NoCrossDetected";
			break;
		case "0x07200304":
			((Control)lab_state).Text = "没有检测到料架";
			((Control)lab_en).Text = "NoMaterialDetected";
			break;
		case "0x07200305":
			((Control)lab_state).Text = "放货空间不足";
			((Control)lab_en).Text = "NoSpace";
			break;
		case "0x07100306":
			((Control)lab_state).Text = "正在进行空间检测";
			((Control)lab_en).Text = "SpaceCheckNow";
			break;
		case "0x07100307":
			((Control)lab_state).Text = "正在进行卡板检测";
			((Control)lab_en).Text = "CardCheckNow";
			break;
		case "0x07100308":
			((Control)lab_state).Text = "正在进行横梁检测";
			((Control)lab_en).Text = "AcrossCheckNow";
			break;
		case "0x07100309":
			((Control)lab_state).Text = "检测结果左右偏差过大";
			((Control)lab_en).Text = "SideMoveBeyondRange";
			break;
		case "0x0710030A":
			((Control)lab_state).Text = "检测到有放货空间";
			((Control)lab_en).Text = "HaveSpace";
			break;
		case "0x0710030B":
			((Control)lab_state).Text = "检测到托盘";
			((Control)lab_en).Text = "FindCard";
			break;
		case "0x0710030C":
			((Control)lab_state).Text = "检测到横梁";
			((Control)lab_en).Text = "FindCrossGirder";
			break;
		case "0x0710030D":
			((Control)lab_state).Text = "感知模块空闲";
			((Control)lab_en).Text = "Idile";
			break;
		case "0x0710030E":
			((Control)lab_state).Text = "检测到目标但不是托盘";
			((Control)lab_en).Text = "GoodsNoGoal";
			break;
		case "0x0710030F":
			((Control)lab_state).Text = "感知模块正在初始化";
			((Control)lab_en).Text = "Initial";
			break;
		case "0x07100310":
			((Control)lab_state).Text = "正在进行料架检测";
			((Control)lab_en).Text = "MaterialCheckNow";
			break;
		case "0x07100311":
			((Control)lab_state).Text = "正在进行卡板高度和位姿检测";
			((Control)lab_en).Text = "CardAndHeightCheckNow";
			break;
		case "0x07100312":
			((Control)lab_state).Text = "正在进行横梁高度检测";
			((Control)lab_en).Text = "AcrossHeightCheckNow";
			break;
		case "0x07100313":
			((Control)lab_state).Text = "正在进行反光板检测";
			((Control)lab_en).Text = "ReflectCheckNow";
			break;
		case "0x07100314":
			((Control)lab_state).Text = "正在进行横梁到位检测";
			((Control)lab_en).Text = "AcrossDistanceCheckNow";
			break;
		case "0x07100315":
			((Control)lab_state).Text = "检测到料架";
			((Control)lab_en).Text = "FindMaterial";
			break;
		case "0x07100316":
			((Control)lab_state).Text = "空间检测时激光被遮挡";
			((Control)lab_en).Text = "LaserObscured";
			break;
		case "0x07100317":
			((Control)lab_state).Text = "正在切换功能模式";
			((Control)lab_en).Text = "ChangeMoudleNow";
			break;
		case "0x07100318":
			((Control)lab_state).Text = "检测到反光板";
			((Control)lab_en).Text = "FindReflect";
			break;
		case "0x07100319":
			((Control)lab_state).Text = "未检测到反光板";
			((Control)lab_en).Text = " NoReflectDetected";
			break;
		}
	}

	private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		runing = false;
		Thread.Sleep(50);
		if (static_Thread)
		{
			m_static_Thread.Abort();
		}
		if (realtime_thread)
		{
			m_realtime_thread.Abort();
		}
		Thread.Sleep(10);
	}

	private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
	{
	}

	private void WorkModeChanged(object sender, EventArgs e)
	{
		if (((ListControl)comBox_workmode).SelectedIndex == 2 || ((ListControl)comBox_workmode).SelectedIndex == 10)
		{
			((Control)labSpaceCheckDIs).Show();
			((Control)txtSpaceCheckDis).Show();
			((Control)label6).Show();
		}
		else
		{
			((Control)labSpaceCheckDIs).Hide();
			((Control)txtSpaceCheckDis).Hide();
			((Control)label6).Hide();
		}
	}

	private void comBox_workmode_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void groupBox2_Enter(object sender, EventArgs e)
	{
	}

	private void menu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
	{
	}

	private void btnSafeCheck_Click(object sender, EventArgs e)
	{
		safetyChannel = Convert.ToInt16(((Control)comBoxSafeChannel).Text);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0ca2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Expected O, but got Unknown
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MainForm));
		menu = new MenuStrip();
		ToolStripMenuItem = new ToolStripMenuItem();
		groupBox_dataFrom = new GroupBox();
		radioBut_ethernet = new RadioButton();
		radioBut_staitic = new RadioButton();
		txtBox_filepath = new TextBox();
		but_scanfile = new Button();
		label2 = new Label();
		but_next = new Button();
		but_start = new Button();
		label3 = new Label();
		comBox_workmode = new ComboBox();
		groupBox2 = new GroupBox();
		lab_en = new Label();
		lab_errorcode = new Label();
		lab_z = new Label();
		label14 = new Label();
		label12 = new Label();
		lab_deg = new Label();
		lab_dist = new Label();
		label9 = new Label();
		lab_y = new Label();
		label7 = new Label();
		lab_x = new Label();
		label5 = new Label();
		lab_state = new Label();
		lab_prompts = new Label();
		label1 = new Label();
		comBox_cardID = new ComboBox();
		label4 = new Label();
		comBox_play_interval = new ComboBox();
		txtBox_frameIndex = new TextBox();
		label13 = new Label();
		txtBox_CheckResult = new TextBox();
		but_stop = new Button();
		labSpaceCheckDIs = new Label();
		txtSpaceCheckDis = new TextBox();
		label6 = new Label();
		btnSafeCheck = new Button();
		comBoxSafeChannel = new ComboBox();
		safety_check_result = new Label();
		((Control)menu).SuspendLayout();
		((Control)groupBox_dataFrom).SuspendLayout();
		((Control)groupBox2).SuspendLayout();
		((Control)this).SuspendLayout();
		((ToolStrip)menu).ImageScalingSize = new Size(20, 20);
		((ToolStrip)menu).Items.AddRange((ToolStripItem[])(object)new ToolStripItem[1] { (ToolStripItem)ToolStripMenuItem });
		componentResourceManager.ApplyResources(menu, "menu");
		((Control)menu).Name = "menu";
		((ToolStrip)menu).ItemClicked += new ToolStripItemClickedEventHandler(menu_ItemClicked);
		((ToolStripItem)ToolStripMenuItem).Name = "ToolStripMenuItem";
		componentResourceManager.ApplyResources(ToolStripMenuItem, "ToolStripMenuItem");
		((ToolStripItem)ToolStripMenuItem).Click += ParamsSettingMenuItem_Click;
		((Control)groupBox_dataFrom).Controls.Add((Control)(object)radioBut_ethernet);
		((Control)groupBox_dataFrom).Controls.Add((Control)(object)radioBut_staitic);
		componentResourceManager.ApplyResources(groupBox_dataFrom, "groupBox_dataFrom");
		((Control)groupBox_dataFrom).Name = "groupBox_dataFrom";
		groupBox_dataFrom.TabStop = false;
		componentResourceManager.ApplyResources(radioBut_ethernet, "radioBut_ethernet");
		((Control)radioBut_ethernet).Name = "radioBut_ethernet";
		((ButtonBase)radioBut_ethernet).UseVisualStyleBackColor = true;
		radioBut_ethernet.CheckedChanged += radioBut_ethernet_CheckedChanged;
		componentResourceManager.ApplyResources(radioBut_staitic, "radioBut_staitic");
		radioBut_staitic.Checked = true;
		((Control)radioBut_staitic).Name = "radioBut_staitic";
		radioBut_staitic.TabStop = true;
		((ButtonBase)radioBut_staitic).UseVisualStyleBackColor = true;
		radioBut_staitic.CheckedChanged += radioBut_staitic_CheckedChanged;
		componentResourceManager.ApplyResources(txtBox_filepath, "txtBox_filepath");
		((Control)txtBox_filepath).Name = "txtBox_filepath";
		componentResourceManager.ApplyResources(but_scanfile, "but_scanfile");
		((Control)but_scanfile).Name = "but_scanfile";
		((ButtonBase)but_scanfile).UseVisualStyleBackColor = true;
		((Control)but_scanfile).Click += but_scanfile_Click;
		componentResourceManager.ApplyResources(label2, "label2");
		((Control)label2).Name = "label2";
		componentResourceManager.ApplyResources(but_next, "but_next");
		((Control)but_next).Name = "but_next";
		((ButtonBase)but_next).UseVisualStyleBackColor = true;
		((Control)but_next).Click += but_next_Click;
		componentResourceManager.ApplyResources(but_start, "but_start");
		((Control)but_start).Name = "but_start";
		((ButtonBase)but_start).UseVisualStyleBackColor = true;
		((Control)but_start).Click += but_start_Click;
		componentResourceManager.ApplyResources(label3, "label3");
		((Control)label3).Name = "label3";
		((ListControl)comBox_workmode).FormattingEnabled = true;
		componentResourceManager.ApplyResources(comBox_workmode, "comBox_workmode");
		((Control)comBox_workmode).Name = "comBox_workmode";
		comBox_workmode.SelectedIndexChanged += comBox_workmode_SelectedIndexChanged;
		((ListControl)comBox_workmode).SelectedValueChanged += WorkModeChanged;
		((Control)groupBox2).Controls.Add((Control)(object)safety_check_result);
		((Control)groupBox2).Controls.Add((Control)(object)comBoxSafeChannel);
		((Control)groupBox2).Controls.Add((Control)(object)btnSafeCheck);
		((Control)groupBox2).Controls.Add((Control)(object)lab_en);
		((Control)groupBox2).Controls.Add((Control)(object)lab_errorcode);
		((Control)groupBox2).Controls.Add((Control)(object)lab_z);
		((Control)groupBox2).Controls.Add((Control)(object)label14);
		((Control)groupBox2).Controls.Add((Control)(object)label12);
		((Control)groupBox2).Controls.Add((Control)(object)lab_deg);
		((Control)groupBox2).Controls.Add((Control)(object)lab_dist);
		((Control)groupBox2).Controls.Add((Control)(object)label9);
		((Control)groupBox2).Controls.Add((Control)(object)lab_y);
		((Control)groupBox2).Controls.Add((Control)(object)label7);
		((Control)groupBox2).Controls.Add((Control)(object)lab_x);
		((Control)groupBox2).Controls.Add((Control)(object)label5);
		((Control)groupBox2).Controls.Add((Control)(object)lab_state);
		componentResourceManager.ApplyResources(groupBox2, "groupBox2");
		((Control)groupBox2).Name = "groupBox2";
		groupBox2.TabStop = false;
		((Control)groupBox2).Enter += groupBox2_Enter;
		componentResourceManager.ApplyResources(lab_en, "lab_en");
		((Control)lab_en).ForeColor = Color.Fuchsia;
		((Control)lab_en).Name = "lab_en";
		componentResourceManager.ApplyResources(lab_errorcode, "lab_errorcode");
		((Control)lab_errorcode).ForeColor = Color.Blue;
		((Control)lab_errorcode).Name = "lab_errorcode";
		componentResourceManager.ApplyResources(lab_z, "lab_z");
		((Control)lab_z).Name = "lab_z";
		componentResourceManager.ApplyResources(label14, "label14");
		((Control)label14).Name = "label14";
		componentResourceManager.ApplyResources(label12, "label12");
		((Control)label12).Name = "label12";
		componentResourceManager.ApplyResources(lab_deg, "lab_deg");
		((Control)lab_deg).Name = "lab_deg";
		componentResourceManager.ApplyResources(lab_dist, "lab_dist");
		((Control)lab_dist).Name = "lab_dist";
		componentResourceManager.ApplyResources(label9, "label9");
		((Control)label9).Name = "label9";
		componentResourceManager.ApplyResources(lab_y, "lab_y");
		((Control)lab_y).Name = "lab_y";
		componentResourceManager.ApplyResources(label7, "label7");
		((Control)label7).Name = "label7";
		componentResourceManager.ApplyResources(lab_x, "lab_x");
		((Control)lab_x).Name = "lab_x";
		componentResourceManager.ApplyResources(label5, "label5");
		((Control)label5).Name = "label5";
		componentResourceManager.ApplyResources(lab_state, "lab_state");
		((Control)lab_state).Name = "lab_state";
		componentResourceManager.ApplyResources(lab_prompts, "lab_prompts");
		((Control)lab_prompts).ForeColor = SystemColors.MenuHighlight;
		((Control)lab_prompts).Name = "lab_prompts";
		componentResourceManager.ApplyResources(label1, "label1");
		((Control)label1).Name = "label1";
		((ListControl)comBox_cardID).FormattingEnabled = true;
		componentResourceManager.ApplyResources(comBox_cardID, "comBox_cardID");
		((Control)comBox_cardID).Name = "comBox_cardID";
		componentResourceManager.ApplyResources(label4, "label4");
		((Control)label4).Name = "label4";
		((ListControl)comBox_play_interval).FormattingEnabled = true;
		componentResourceManager.ApplyResources(comBox_play_interval, "comBox_play_interval");
		((Control)comBox_play_interval).Name = "comBox_play_interval";
		componentResourceManager.ApplyResources(txtBox_frameIndex, "txtBox_frameIndex");
		((Control)txtBox_frameIndex).Name = "txtBox_frameIndex";
		componentResourceManager.ApplyResources(label13, "label13");
		((Control)label13).Name = "label13";
		componentResourceManager.ApplyResources(txtBox_CheckResult, "txtBox_CheckResult");
		((Control)txtBox_CheckResult).Name = "txtBox_CheckResult";
		componentResourceManager.ApplyResources(but_stop, "but_stop");
		((Control)but_stop).Name = "but_stop";
		((ButtonBase)but_stop).UseVisualStyleBackColor = true;
		((Control)but_stop).Click += but_stop_Click;
		componentResourceManager.ApplyResources(labSpaceCheckDIs, "labSpaceCheckDIs");
		((Control)labSpaceCheckDIs).Name = "labSpaceCheckDIs";
		componentResourceManager.ApplyResources(txtSpaceCheckDis, "txtSpaceCheckDis");
		((Control)txtSpaceCheckDis).Name = "txtSpaceCheckDis";
		componentResourceManager.ApplyResources(label6, "label6");
		((Control)label6).Name = "label6";
		componentResourceManager.ApplyResources(btnSafeCheck, "btnSafeCheck");
		((Control)btnSafeCheck).Name = "btnSafeCheck";
		((ButtonBase)btnSafeCheck).UseVisualStyleBackColor = true;
		((Control)btnSafeCheck).Click += btnSafeCheck_Click;
		((ListControl)comBoxSafeChannel).FormattingEnabled = true;
		componentResourceManager.ApplyResources(comBoxSafeChannel, "comBoxSafeChannel");
		((Control)comBoxSafeChannel).Name = "comBoxSafeChannel";
		componentResourceManager.ApplyResources(safety_check_result, "safety_check_result");
		((Control)safety_check_result).Name = "safety_check_result";
		componentResourceManager.ApplyResources(this, "$this");
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Control)this).Controls.Add((Control)(object)label6);
		((Control)this).Controls.Add((Control)(object)txtSpaceCheckDis);
		((Control)this).Controls.Add((Control)(object)labSpaceCheckDIs);
		((Control)this).Controls.Add((Control)(object)but_stop);
		((Control)this).Controls.Add((Control)(object)txtBox_CheckResult);
		((Control)this).Controls.Add((Control)(object)label13);
		((Control)this).Controls.Add((Control)(object)txtBox_frameIndex);
		((Control)this).Controls.Add((Control)(object)label4);
		((Control)this).Controls.Add((Control)(object)comBox_play_interval);
		((Control)this).Controls.Add((Control)(object)label1);
		((Control)this).Controls.Add((Control)(object)comBox_cardID);
		((Control)this).Controls.Add((Control)(object)lab_prompts);
		((Control)this).Controls.Add((Control)(object)groupBox2);
		((Control)this).Controls.Add((Control)(object)label3);
		((Control)this).Controls.Add((Control)(object)comBox_workmode);
		((Control)this).Controls.Add((Control)(object)but_start);
		((Control)this).Controls.Add((Control)(object)but_next);
		((Control)this).Controls.Add((Control)(object)label2);
		((Control)this).Controls.Add((Control)(object)but_scanfile);
		((Control)this).Controls.Add((Control)(object)txtBox_filepath);
		((Control)this).Controls.Add((Control)(object)groupBox_dataFrom);
		((Control)this).Controls.Add((Control)(object)menu);
		((Form)this).MainMenuStrip = menu;
		((Control)this).Name = "MainForm";
		((Form)this).FormClosing += new FormClosingEventHandler(MainForm_FormClosing);
		((Form)this).FormClosed += new FormClosedEventHandler(MainForm_FormClosed);
		((Form)this).Load += MainForm_Load;
		((Control)menu).ResumeLayout(false);
		((Control)menu).PerformLayout();
		((Control)groupBox_dataFrom).ResumeLayout(false);
		((Control)groupBox_dataFrom).PerformLayout();
		((Control)groupBox2).ResumeLayout(false);
		((Control)groupBox2).PerformLayout();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}
}
