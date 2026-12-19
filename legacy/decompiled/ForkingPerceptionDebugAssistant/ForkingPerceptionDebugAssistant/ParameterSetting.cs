using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace ForkingPerceptionDebugAssistant;

public class ParameterSetting : Form
{
	private AGVParam m_agv_param;

	private Dictionary<string, string> params_dir = new Dictionary<string, string>();

	private Dictionary<string, string> params_description_dir = new Dictionary<string, string>();

	private Dictionary<int, Dictionary<string, string>> cards_dir = new Dictionary<int, Dictionary<string, string>>();

	private Dictionary<string, string> card_description_dir = new Dictionary<string, string>();

	private string m_paramsXmlPath = Path.Combine(Directory.GetCurrentDirectory(), "config\\ForkingPerception.config");

	private string m_cardsXmlPath = Path.Combine(Directory.GetCurrentDirectory(), "config\\Cards.config");

	private IContainer components;

	private TableLayoutPanel tableLayoutPanel1;

	private Panel panel1;

	private Label lab_description;

	private Button btn_ensure;

	private Panel panel2;

	private ListView listView_guide;

	private DataGridView dataGrid_params;

	private Button btn_apply;

	private Label label1;

	private Panel panel3;

	private Panel panel4;

	public ParameterSetting()
	{
		InitializeComponent();
	}

	private void readConfigParames()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Invalid comparison between Unknown and I4
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Invalid comparison between Unknown and I4
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Expected O, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Invalid comparison between Unknown and I4
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Expected O, but got Unknown
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Invalid comparison between Unknown and I4
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Expected O, but got Unknown
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Invalid comparison between Unknown and I4
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Expected O, but got Unknown
		//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Invalid comparison between Unknown and I4
		//IL_06af: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b6: Expected O, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Invalid comparison between Unknown and I4
		XmlDocument val = new XmlDocument();
		XmlDocument val2 = new XmlDocument();
		if (!File.Exists(m_paramsXmlPath))
		{
			((Control)lab_description).Text = m_paramsXmlPath + "文件不存在";
			return;
		}
		if (!File.Exists(m_cardsXmlPath))
		{
			((Control)lab_description).Text = m_cardsXmlPath + "文件不存在";
			return;
		}
		XmlReaderSettings val3 = new XmlReaderSettings();
		try
		{
			XmlReader val4 = XmlReader.Create(m_paramsXmlPath, val3);
			val.Load(val4);
			val4.Close();
			XmlReader val5 = XmlReader.Create(m_cardsXmlPath, val3);
			val2.Load(val5);
			val5.Close();
		}
		catch (Exception ex)
		{
			((Control)lab_description).Text = ex.ToString();
			return;
		}
		_ = val.DocumentElement;
		string text = "";
		foreach (XmlNode item in val.GetElementsByTagName("Scan").Item(0))
		{
			XmlNode val6 = item;
			if ((int)val6.NodeType == 1)
			{
				text = ((XmlNode)val6.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val6.Attributes["name"]).Value, ((XmlNode)val6.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val6.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item2 in val.GetElementsByTagName("Calibration").Item(0))
		{
			XmlNode val7 = item2;
			if ((int)val7.NodeType == 1)
			{
				text = ((XmlNode)val7.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val7.Attributes["name"]).Value, ((XmlNode)val7.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val7.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item3 in val.GetElementsByTagName("Detector").Item(0))
		{
			XmlNode val8 = item3;
			if ((int)val8.NodeType == 1)
			{
				text = ((XmlNode)val8.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val8.Attributes["name"]).Value, ((XmlNode)val8.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val8.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item4 in val.GetElementsByTagName("PalletDet").Item(0))
		{
			XmlNode val9 = item4;
			if ((int)val9.NodeType == 1)
			{
				text = ((XmlNode)val9.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val9.Attributes["name"]).Value, ((XmlNode)val9.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val9.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item5 in val.GetElementsByTagName("SpaceDet").Item(0))
		{
			XmlNode val10 = item5;
			if ((int)val10.NodeType == 1)
			{
				text = ((XmlNode)val10.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val10.Attributes["name"]).Value, ((XmlNode)val10.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val10.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item6 in val.GetElementsByTagName("MsScan").Item(0))
		{
			XmlNode val11 = item6;
			if ((int)val11.NodeType == 1)
			{
				text = ((XmlNode)val11.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val11.Attributes["name"]).Value, ((XmlNode)val11.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val11.Attributes["name"]).Value, text);
			}
		}
		foreach (XmlNode item7 in val.GetElementsByTagName("Switch").Item(0))
		{
			XmlNode val12 = item7;
			if ((int)val12.NodeType == 1)
			{
				text = ((XmlNode)val12.Attributes["description"]).Value;
				params_dir.Add(((XmlNode)val12.Attributes["name"]).Value, ((XmlNode)val12.Attributes["value"]).Value);
				params_description_dir.Add(((XmlNode)val12.Attributes["name"]).Value, text);
			}
		}
		XmlNodeList elementsByTagName = val2.GetElementsByTagName("card");
		params_dir["card_type"] = elementsByTagName.Count.ToString();
		for (int i = 0; i < elementsByTagName.Count; i++)
		{
			if (i == 0)
			{
				card_description_dir.Add("card_id", "卡板类型编号");
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (XmlNode item8 in elementsByTagName.Item(i))
			{
				XmlNode val13 = item8;
				if ((int)val13.NodeType == 1)
				{
					text = ((XmlNode)val13.Attributes["description"]).Value;
					dictionary.Add(((XmlNode)val13.Attributes["name"]).Value, ((XmlNode)val13.Attributes["value"]).Value);
					if (i == 0)
					{
						card_description_dir.Add(((XmlNode)val13.Attributes["name"]).Value, text);
					}
				}
			}
			cards_dir.Add(i, dictionary);
		}
	}

	private void ParameterSetting_Load(object sender, EventArgs e)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		((Control)this).Width = 1000;
		((Control)this).Height = 700;
		((Control)panel3).Height = 550;
		listView_guide.View = (View)3;
		listView_guide.FullRowSelect = true;
		((Control)listView_guide).Cursor = Cursors.Default;
		listView_guide.MultiSelect = false;
		listView_guide.Columns.Add("");
		listView_guide.Columns[0].Width = ((Control)listView_guide).Width;
		ImageList val = new ImageList();
		val.ImageSize = new Size(1, 40);
		listView_guide.SmallImageList = val;
		ListViewItem val2 = new ListViewItem();
		((Control)listView_guide).Width = 180;
		val2.Text = "叉臂模块参数";
		listView_guide.Items.Add(val2);
		ListViewItem val3 = new ListViewItem();
		val3.Text = "卡板类型参数";
		listView_guide.Items.Add(val3);
		listView_guide.HideSelection = false;
		listView_guide.Items[0].Selected = true;
		listView_guide.Items[0].Focused = true;
		((Control)lab_description).Text = "叉臂感知模块,激光参数,过滤激光点,匹配等参数";
		((Control)lab_description).AutoSize = true;
		((Control)lab_description).MaximumSize = new Size(300, 0);
		dataGrid_params.MultiSelect = false;
		dataGrid_params.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		dataGrid_params.Columns.Add("name", "属性");
		dataGrid_params.Columns.Add("value", "值");
		dataGrid_params.Columns.Add("default", "默认值");
		dataGrid_params.Columns.Add("rangemin", "最小范围");
		dataGrid_params.Columns.Add("rangemax", "最大范围");
		((DataGridViewBand)dataGrid_params.Columns["name"]).ReadOnly = true;
		((DataGridViewBand)dataGrid_params.Columns["value"]).ReadOnly = false;
		((DataGridViewBand)dataGrid_params.Columns["default"]).ReadOnly = true;
		((DataGridViewBand)dataGrid_params.Columns["rangemin"]).ReadOnly = true;
		((DataGridViewBand)dataGrid_params.Columns["rangemax"]).ReadOnly = true;
		int width = ((Control)dataGrid_params).Width / ((BaseCollection)dataGrid_params.Columns).Count;
		for (int i = 0; i < ((BaseCollection)dataGrid_params.Columns).Count; i++)
		{
			dataGrid_params.Columns[i].Width = width;
		}
		dataGrid_params.Columns[0].Width = 300;
		((Control)dataGrid_params).Font = new Font("宋体", 12f);
		m_agv_param.fork_length = 930f;
		readConfigParames();
		displayParames();
	}

	private void displayParames()
	{
		dataGrid_params.Rows.Clear();
		dataGrid_params.Rows.Add(new object[5]
		{
			"Scan",
			params_dir["Scan"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_brand",
			params_dir["laser_brand"],
			"hokuyo",
			"0",
			"360"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_ip",
			params_dir["laser_ip"],
			"192.168.0.10",
			"192.168.0.1",
			"192.168.1.100"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_port",
			params_dir["laser_port"],
			"10940",
			"2368",
			"10940"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"scan_resolution",
			params_dir["scan_resolution"],
			"1",
			"0",
			"360"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"scan_angle_range",
			params_dir["scan_angle_range"],
			"360",
			"0°",
			"360"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"scan_flip_for_x",
			params_dir["scan_flip_for_x"],
			"true",
			"false",
			"true"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"scan_flip_for_y",
			params_dir["scan_flip_for_y"],
			"false",
			"false",
			"true"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"Calibration",
			params_dir["Calibration"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"fork_end_x",
			params_dir["fork_end_x"],
			"0",
			"-9999",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"fork_end_y",
			params_dir["fork_end_y"],
			"0",
			"-9999",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"fork_end_th",
			params_dir["fork_end_th"],
			"0",
			"-90",
			"90"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_x",
			params_dir["laser_x"],
			"0",
			"-9999",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_y",
			params_dir["laser_y"],
			"0",
			"-9999",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"laser_th",
			params_dir["laser_th"],
			"0",
			"-90",
			"90"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"Detector",
			params_dir["Detector"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"scan_dist_range",
			params_dir["scan_dist_range"],
			"10000",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"check_line_method",
			params_dir["check_line_method"],
			"3",
			"1",
			"3"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"compose_number",
			params_dir["compose_number"],
			"5",
			"0",
			"5"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"search_centre_angle",
			params_dir["search_centre_angle"],
			"0",
			"-90",
			"90"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"search_angle_radius",
			params_dir["search_angle_radius"],
			"40",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"search_width_radius",
			params_dir["search_width_radius"],
			"600",
			"0",
			"600"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"nearpoint_dist",
			params_dir["nearpoint_dist"],
			"30",
			"0",
			"100"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"PalletDet",
			params_dir["PalletDet"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"tilet_angle_range",
			params_dir["tilet_angle_range"],
			"10",
			"0",
			"10"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"deviation_both_pallet",
			params_dir["deviation_both_pallet"],
			"25",
			"0",
			"999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"deviation_pallet_width",
			params_dir["deviation_pallet_width"],
			"25",
			"0",
			"999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"pallet_max_dist",
			params_dir["pallet_max_dist"],
			"1800",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"pallet_min_dist",
			params_dir["pallet_min_dist"],
			"1000",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"pallet_angle_range",
			params_dir["pallet_angle_range"],
			"50",
			"0",
			"90"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"interval_both_point",
			params_dir["interval_both_point"],
			"3",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"dist_adaption_reserve",
			params_dir["dist_adaption_reserve"],
			"100",
			"0",
			"200"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"limit_angle_range",
			params_dir["limit_angle_range"],
			"1",
			"0",
			"2"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"limit_angle",
			params_dir["limit_angle"],
			"4",
			"0",
			"5"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"limit_y_range",
			params_dir["limit_y_range"],
			"20",
			"0",
			"50"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"limit_y",
			params_dir["limit_y"],
			"100",
			"0",
			"150"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"refelect_min_intensity",
			params_dir["refelect_min_intensity"],
			"150",
			"0",
			"255"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"sta_no_goals_count",
			params_dir["sta_no_goals_count"],
			"10",
			"0",
			"20"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"card_type",
			params_dir["card_type"],
			"1",
			"0",
			"999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"pallet_maxsize_rate",
			params_dir["pallet_maxsize_rate"],
			"3.7",
			"0.0",
			"10.0"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"SpaceDet",
			params_dir["SpaceDet"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"min_safe_dist_x",
			params_dir["min_safe_dist_x"],
			"50",
			"0",
			"200"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"min_safe_dist_y",
			params_dir["min_safe_dist_y"],
			"50",
			"0",
			"200"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"space_check_min_dist",
			params_dir["space_check_min_dist"],
			"1000",
			"0",
			"1500"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"space_check_dist",
			params_dir["space_check_dist"],
			"1000",
			"0",
			"1500"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"space_check_additional_x",
			params_dir["space_check_additional_x"],
			"100",
			"0",
			"300"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"additional_detection_distance",
			params_dir["additional_detection_distance"],
			"200",
			"0",
			"500"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"space_adaption_reserve",
			params_dir["space_adaption_reserve"],
			"100",
			"0",
			"200"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"backward_min_length",
			params_dir["backward_min_length"],
			"200",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"backward_max_length",
			params_dir["backward_max_length"],
			"1500",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"backward_width",
			params_dir["backward_width"],
			"600",
			"0",
			"999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"obstacle_size",
			params_dir["obstacle_size"],
			"60",
			"10",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"expand_cross_dist",
			params_dir["expand_cross_dist"],
			"0",
			"0",
			"99"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"expand_lengthways_dist",
			params_dir["expand_lengthways_dist"],
			"0",
			"0",
			"99"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"MsScan",
			params_dir["MsScan"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_card_search_height_radius",
			params_dir["ms_card_search_height_radius"],
			"100",
			"50",
			"200"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"allow_theory_height_offset",
			params_dir["allow_theory_height_offset"],
			"50",
			"0",
			"100"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_enter_card_height_offset",
			params_dir["ms_enter_card_height_offset"],
			"-30",
			"-100",
			"100"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_across_height_offset",
			params_dir["ms_across_height_offset"],
			"-30",
			"-100",
			"100"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_pallet_height_difference",
			params_dir["ms_pallet_height_difference"],
			"0",
			"100",
			"50"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"height_sta_times",
			params_dir["height_sta_times"],
			"5",
			"1",
			"10"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"sta_find_goals_count",
			params_dir["sta_find_goals_count"],
			"20",
			"0",
			"9999"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"move_and_scan_min_goals_count",
			params_dir["move_and_scan_min_goals_count"],
			"5",
			"0",
			"5"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"Switch",
			params_dir["Switch"],
			"------",
			"------",
			"------"
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"adaption_goal_limit_switch",
			params_dir["adaption_goal_limit_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"backward_log_switch",
			params_dir["backward_log_switch"],
			"false",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"display_switch",
			params_dir["display_switch"],
			"false",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"printf_switch",
			params_dir["printf_switch"],
			"false",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"log_switch",
			params_dir["log_switch"],
			"false",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"detect_card_switch",
			params_dir["detect_card_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"detect_across_switch",
			params_dir["detect_across_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"detect_space_switch",
			params_dir["detect_space_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"space_adaption_switch",
			params_dir["space_adaption_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_detect_across_distance_switch",
			params_dir["ms_detect_across_distance_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"ms_detect_across_height_switch",
			params_dir["ms_detect_across_height_switch"],
			"true",
			"",
			""
		});
		dataGrid_params.Rows.Add(new object[5]
		{
			"safety_check_switch",
			params_dir["safety_check_switch"],
			"true",
			"",
			""
		});
	}

	private void displayCards()
	{
		dataGrid_params.Rows.Clear();
		foreach (int key in cards_dir.Keys)
		{
			dataGrid_params.Rows.Add(new object[2] { "card_id", key });
			dataGrid_params.Rows.Add(new object[5]
			{
				"is_pallet_reflect",
				cards_dir[key]["is_pallet_reflect"],
				"false",
				"false",
				"true"
			});
			dataGrid_params.Rows.Add(new object[5]
			{
				"card_length",
				cards_dir[key]["card_length"],
				"1200",
				"0",
				"9999"
			});
			dataGrid_params.Rows.Add(new object[5]
			{
				"pallet",
				cards_dir[key]["pallet"],
				"",
				"",
				""
			});
			dataGrid_params.Rows.Add(new object[5]
			{
				"hole",
				cards_dir[key]["hole"],
				"",
				"",
				""
			});
		}
	}

	private void but_ensure_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlDocument val2 = new XmlDocument();
		val.Load(m_paramsXmlPath);
		foreach (KeyValuePair<string, string> item in params_dir)
		{
			((XmlNode)((XmlNode)val).SelectSingleNode("//param[@name='" + item.Key + "']").Attributes["value"]).Value = item.Value;
		}
		val.Save(m_paramsXmlPath);
		val2.Load(m_cardsXmlPath);
		foreach (KeyValuePair<int, Dictionary<string, string>> item2 in cards_dir)
		{
			((XmlNode)val2).SelectNodes("//card[@id='" + item2.Key + "']/*");
			foreach (KeyValuePair<string, string> item3 in item2.Value)
			{
				((XmlNode)((XmlNode)val2).SelectSingleNode("//card[@id='" + item2.Key + "']/param[@name='" + item3.Key + "']").Attributes["value"]).Value = item3.Value;
			}
		}
		val2.Save(m_cardsXmlPath);
		((Form)this).Close();
		ForkingPerception.LoadParameters(m_agv_param);
	}

	private void listView_guide_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listView_guide.SelectedIndices.Count != 0 && listView_guide.FocusedItem != null)
		{
			switch (listView_guide.FocusedItem.Index)
			{
			case 0:
				((Control)lab_description).Text = "叉臂感知模块,激光参数,过滤激光点,匹配等参数";
				displayParames();
				break;
			case 1:
				((Control)lab_description).Text = "各类型卡板几何参数";
				displayCards();
				break;
			}
		}
	}

	private void dataGrid_params_MouseClick(object sender, MouseEventArgs e)
	{
		int index = ((DataGridViewBand)dataGrid_params.CurrentRow).Index;
		((DataGridViewBand)dataGrid_params.Rows[index]).Selected = true;
		dataGrid_params.CurrentCell = dataGrid_params.Rows[index].Cells["value"];
		dataGrid_params.BeginEdit(true);
		string text = "";
		switch (listView_guide.FocusedItem.Index)
		{
		case 0:
			if (dataGrid_params.Rows[index].Cells["name"].Value != null)
			{
				text = dataGrid_params.Rows[index].Cells["name"].Value.ToString();
				((Control)lab_description).Text = params_description_dir[text];
			}
			break;
		case 1:
			if (dataGrid_params.Rows[index].Cells["name"].Value != null)
			{
				text = dataGrid_params.Rows[index].Cells["name"].Value.ToString();
				((Control)lab_description).Text = card_description_dir[text];
			}
			break;
		}
	}

	private void btn_apply_Click(object sender, EventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		XmlDocument val = new XmlDocument();
		XmlDocument val2 = new XmlDocument();
		switch (listView_guide.FocusedItem.Index)
		{
		case 0:
		{
			val.Load(m_paramsXmlPath);
			for (int k = 0; k < dataGrid_params.RowCount - 1; k++)
			{
				string text4 = dataGrid_params.Rows[k].Cells[0].Value.ToString();
				string value2 = dataGrid_params.Rows[k].Cells[1].Value.ToString();
				((XmlNode)((XmlNode)val).SelectSingleNode("//param[@name='" + text4 + "']").Attributes["value"]).Value = value2;
			}
			val.Save(m_paramsXmlPath);
			break;
		}
		case 1:
		{
			val2.Load(m_cardsXmlPath);
			for (int i = 0; i < dataGrid_params.RowCount - 1; i++)
			{
				string text = dataGrid_params.Rows[i].Cells[0].Value.ToString();
				string text2 = dataGrid_params.Rows[i].Cells[1].Value.ToString();
				if (text.CompareTo("card_id") == 0)
				{
					XmlNodeList val3 = ((XmlNode)val2).SelectNodes("//card[@id='" + text2 + "']/*");
					for (int j = i + 1; j < i + 1 + val3.Count; j++)
					{
						string text3 = dataGrid_params.Rows[j].Cells[0].Value.ToString();
						string value = dataGrid_params.Rows[j].Cells[1].Value.ToString();
						((XmlNode)((XmlNode)val2).SelectSingleNode("//card[@id='" + text2 + "']/param[@name='" + text3 + "']").Attributes["value"]).Value = value;
					}
					i += val3.Count;
				}
			}
			val2.Save(m_cardsXmlPath);
			break;
		}
		}
	}

	private void dataGrid_params_CellValueChanged(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = dataGrid_params.CurrentCell.RowIndex;
		string key = dataGrid_params.Rows[rowIndex].Cells[0].Value.ToString();
		string value = dataGrid_params.Rows[rowIndex].Cells[1].Value.ToString();
		if (listView_guide.FocusedItem.Index == 0)
		{
			params_dir[key] = value;
			return;
		}
		int count = cards_dir[0].Count;
		cards_dir[rowIndex / (count + 1)][key] = value;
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
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected O, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected O, but got Unknown
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected O, but got Unknown
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected O, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Expected O, but got Unknown
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0765: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0853: Unknown result type (might be due to invalid IL or missing references)
		tableLayoutPanel1 = new TableLayoutPanel();
		panel1 = new Panel();
		panel4 = new Panel();
		lab_description = new Label();
		label1 = new Label();
		btn_apply = new Button();
		btn_ensure = new Button();
		panel3 = new Panel();
		dataGrid_params = new DataGridView();
		panel2 = new Panel();
		listView_guide = new ListView();
		((Control)tableLayoutPanel1).SuspendLayout();
		((Control)panel1).SuspendLayout();
		((Control)panel4).SuspendLayout();
		((Control)panel3).SuspendLayout();
		((ISupportInitialize)dataGrid_params).BeginInit();
		((Control)panel2).SuspendLayout();
		((Control)this).SuspendLayout();
		tableLayoutPanel1.ColumnCount = 2;
		tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 19.07051f));
		tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 80.92949f));
		tableLayoutPanel1.Controls.Add((Control)(object)panel1, 1, 0);
		tableLayoutPanel1.Controls.Add((Control)(object)panel2, 0, 0);
		((Control)tableLayoutPanel1).Dock = (DockStyle)5;
		((Control)tableLayoutPanel1).Location = new Point(0, 0);
		((Control)tableLayoutPanel1).Margin = new Padding(4);
		((Control)tableLayoutPanel1).Name = "tableLayoutPanel1";
		tableLayoutPanel1.RowCount = 1;
		tableLayoutPanel1.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		((Control)tableLayoutPanel1).Size = new Size(832, 509);
		((Control)tableLayoutPanel1).TabIndex = 0;
		((Control)panel1).Controls.Add((Control)(object)panel4);
		((Control)panel1).Controls.Add((Control)(object)panel3);
		((Control)panel1).Dock = (DockStyle)5;
		((Control)panel1).Location = new Point(162, 4);
		((Control)panel1).Margin = new Padding(4);
		((Control)panel1).Name = "panel1";
		((Control)panel1).Size = new Size(666, 501);
		((Control)panel1).TabIndex = 0;
		((Control)panel4).Controls.Add((Control)(object)lab_description);
		((Control)panel4).Controls.Add((Control)(object)label1);
		((Control)panel4).Controls.Add((Control)(object)btn_apply);
		((Control)panel4).Controls.Add((Control)(object)btn_ensure);
		((Control)panel4).Dock = (DockStyle)5;
		((Control)panel4).Location = new Point(0, 385);
		((Control)panel4).Name = "panel4";
		((Control)panel4).Size = new Size(666, 116);
		((Control)panel4).TabIndex = 7;
		((Control)lab_description).AutoSize = true;
		((Control)lab_description).Font = new Font("宋体", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)lab_description).Location = new Point(85, 29);
		((Control)lab_description).Margin = new Padding(4, 0, 4, 0);
		((Control)lab_description).Name = "lab_description";
		((Control)lab_description).Size = new Size(159, 20);
		((Control)lab_description).TabIndex = 2;
		((Control)lab_description).Text = "lab_description";
		((Control)label1).AutoSize = true;
		((Control)label1).Font = new Font("宋体", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)label1).Location = new Point(18, 29);
		((Control)label1).Margin = new Padding(4, 0, 4, 0);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(59, 20);
		((Control)label1).TabIndex = 5;
		((Control)label1).Text = "备注:";
		((Control)btn_apply).Anchor = (AnchorStyles)9;
		((Control)btn_apply).Font = new Font("宋体", 13.8f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_apply).Location = new Point(433, 21);
		((Control)btn_apply).Margin = new Padding(4);
		((Control)btn_apply).Name = "btn_apply";
		((Control)btn_apply).Size = new Size(103, 61);
		((Control)btn_apply).TabIndex = 4;
		((Control)btn_apply).Text = "应 用";
		((ButtonBase)btn_apply).UseVisualStyleBackColor = true;
		((Control)btn_apply).Click += btn_apply_Click;
		((Control)btn_ensure).Anchor = (AnchorStyles)9;
		((Control)btn_ensure).Font = new Font("宋体", 13.8f, (FontStyle)0, (GraphicsUnit)3, (byte)134);
		((Control)btn_ensure).Location = new Point(554, 21);
		((Control)btn_ensure).Margin = new Padding(4);
		((Control)btn_ensure).Name = "btn_ensure";
		((Control)btn_ensure).Size = new Size(103, 61);
		((Control)btn_ensure).TabIndex = 1;
		((Control)btn_ensure).Text = "确 定";
		((ButtonBase)btn_ensure).UseVisualStyleBackColor = true;
		((Control)btn_ensure).Click += but_ensure_Click;
		((Control)panel3).Controls.Add((Control)(object)dataGrid_params);
		((Control)panel3).Dock = (DockStyle)1;
		((Control)panel3).Location = new Point(0, 0);
		((Control)panel3).Name = "panel3";
		((Control)panel3).Size = new Size(666, 385);
		((Control)panel3).TabIndex = 6;
		dataGrid_params.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		((Control)dataGrid_params).Dock = (DockStyle)5;
		((Control)dataGrid_params).Location = new Point(0, 0);
		((Control)dataGrid_params).Margin = new Padding(4);
		((Control)dataGrid_params).Name = "dataGrid_params";
		dataGrid_params.RowTemplate.Height = 23;
		((Control)dataGrid_params).Size = new Size(666, 385);
		((Control)dataGrid_params).TabIndex = 3;
		dataGrid_params.CellValueChanged += new DataGridViewCellEventHandler(dataGrid_params_CellValueChanged);
		((Control)dataGrid_params).MouseClick += new MouseEventHandler(dataGrid_params_MouseClick);
		((Control)panel2).Controls.Add((Control)(object)listView_guide);
		((Control)panel2).Dock = (DockStyle)5;
		((Control)panel2).Location = new Point(4, 4);
		((Control)panel2).Margin = new Padding(4);
		((Control)panel2).Name = "panel2";
		((Control)panel2).Size = new Size(150, 501);
		((Control)panel2).TabIndex = 1;
		((Control)listView_guide).Cursor = Cursors.VSplit;
		((Control)listView_guide).Dock = (DockStyle)5;
		((Control)listView_guide).Font = new Font("宋体", 12f);
		listView_guide.FullRowSelect = true;
		listView_guide.HideSelection = false;
		((Control)listView_guide).Location = new Point(0, 0);
		((Control)listView_guide).Margin = new Padding(4);
		((Control)listView_guide).Name = "listView_guide";
		((Control)listView_guide).Size = new Size(150, 501);
		((Control)listView_guide).TabIndex = 0;
		listView_guide.UseCompatibleStateImageBehavior = false;
		listView_guide.View = (View)1;
		listView_guide.SelectedIndexChanged += listView_guide_SelectedIndexChanged;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(8f, 15f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(832, 509);
		((Control)this).Controls.Add((Control)(object)tableLayoutPanel1);
		((Form)this).Margin = new Padding(4);
		((Control)this).Name = "ParameterSetting";
		((Control)this).Text = "参数设置";
		((Form)this).Load += ParameterSetting_Load;
		((Control)tableLayoutPanel1).ResumeLayout(false);
		((Control)panel1).ResumeLayout(false);
		((Control)panel4).ResumeLayout(false);
		((Control)panel4).PerformLayout();
		((Control)panel3).ResumeLayout(false);
		((ISupportInitialize)dataGrid_params).EndInit();
		((Control)panel2).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}
}
