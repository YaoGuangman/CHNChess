using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;//

namespace CHNChess
{
    public partial class Option : Form
    {
        public Option()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 初始化获取原来设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Option_Load(object sender, EventArgs e)
        {
            //默认值
            numericUpDown1.Value = 1;
            numericUpDown2.Value = 0;
            checkBox1.Checked = false;
            textBox1.Text = Application.StartupPath + "\\ChessBook.mdb";

            //加载设置信息
            if (File.Exists("Option.ini"))
            {
                List<string> option = FileControl.ReadFile("Option.ini");

                if (option[0].Trim() != "")
                {
                    numericUpDown1.Value = int.Parse(option[0]);
                }
                if (option[1].Trim() != "")
                {
                    numericUpDown2.Value = int.Parse(option[1]);
                }
                if (option[2].Trim() != "")
                {
                    if (option[2] == "true")
                    {
                        checkBox1.Checked = true;
                    }
                }
                if (option[3].Trim() != "")
                {
                    textBox1.Text = option[3];
                }
            }
        }

        /// <summary>
        /// 保存设置结果
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            //设置信息
            List<string> option = new List<string>();
            option.Add(numericUpDown1.Value.ToString());
            option.Add(numericUpDown2.Value.ToString());
            if (checkBox1.Checked)
            {
                option.Add("true");
            }
            else
            {
                option.Add("false");
            }
            option.Add(textBox1.Text);

            //保存配置
            FileControl.WriteFile("Option.ini", option);

            //重启程序
            DialogResult dialogResult = MessageBox.Show("设置成功，是否重启程序使配置生效", "系统提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                //重启程序
                System.Diagnostics.Process.Start(Application.ExecutablePath);
                Application.ExitThread();
            }

            //关闭窗口
            this.Close();
        }

        /// <summary>
        /// 浏览开局库文件路径
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            //打开文件
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.Filter = "开局库文件 Access File (*.mdb)|*.mdb|All File(*.*)|*.*";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
            }
        }
    }
}