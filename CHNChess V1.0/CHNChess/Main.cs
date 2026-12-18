using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;//
using CHNChess.AI;//引入AI 

namespace CHNChess
{
    public partial class Main : Form
    {
        //构建游戏
        private Game game;

        /// <summary>
        /// 最大搜索深度
        /// </summary>
        private int gameSearchDepth = 1;

        /// <summary>
        /// 最大搜索秒数
        /// </summary>
        private int gameSearchSeconds = 0;

        /// <summary>
        /// 是否加载开局库
        /// </summary>
        private bool isApplyChessBook = false;

        /// <summary>
        /// 开局库文件路径
        /// </summary>
        private string mdbChessBookFilePath= Application.StartupPath + "\\ChessBook.mdb";

        /// <summary>
        /// 记录的移动列表
        /// </summary>
        private List<string> gameMoveList = new List<string>();

        /// <summary>
        /// 记录游戏结果
        /// </summary>
        private string gameResultInfo;


        public Main()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 初始化窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Load(object sender, EventArgs e)
        {
            //加载设置信息
            if (File.Exists("Option.ini"))
            {
                List<string> option = FileControl.ReadFile("Option.ini");

                if (option[0].Trim() != "")
                {
                    gameSearchDepth = int.Parse(option[0]);
                }
                if (option[1].Trim() != "")
                {
                    gameSearchSeconds = int.Parse(option[1]);
                }
                if (option[2].Trim() != "")
                {
                    isApplyChessBook = bool.Parse(option[2]);
                }
                if (option[3].Trim() != "")
                {
                    mdbChessBookFilePath = option[3];
                }
            }

            //如果开局库文件不存在，则不使用开局库
            if (!File.Exists(mdbChessBookFilePath))
            {
                isApplyChessBook = false;
            }

            //设置计数器
            label2.Text = gameSearchSeconds.ToString();

            //打开引导页面
            Loading load = new Loading();
            load.ShowDialog();
        }

        /// <summary>
        /// 刷新界面
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Resize(object sender, EventArgs e)
        {
            game.RefreshChessBoard();
        }

        /// <summary>
        /// 初始化加载程序
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Shown(object sender, EventArgs e)
        {
            //构造画板
            System.Drawing.Graphics g = this.panel1.CreateGraphics();
            game = new Game(g, mdbChessBookFilePath);
            game.Start(gameSearchDepth, gameSearchSeconds, isApplyChessBook, false);
            label1.Text = "";
        }

        /// <summary>
        /// AI性能设置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button11_Click(object sender, EventArgs e)
        {
            Option option = new Option();
            option.ShowDialog();
        }

        /// <summary>
        /// 记录鼠标位置
        /// </summary>
        private int mouseDownX, mouseDownY;

        /// <summary>
        /// 人下棋
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //鼠标点击位置
                mouseDownX = e.X;
                mouseDownY = e.Y;

                timer1.Enabled = true;

                //开始后台线程执行游戏
                backgroundWorker1.RunWorkerAsync();
            }
        }

        /// <summary>
        /// 新的一局
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //构造画板
                System.Drawing.Graphics g = this.panel1.CreateGraphics();
                game = new Game(g, mdbChessBookFilePath);
                game.Start(gameSearchDepth, gameSearchSeconds, isApplyChessBook, false);
                label1.Text = "";
            }
        }

        /// <summary>
        /// 玩家执黑
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //构造棋盘类，棋子类
                System.Drawing.Graphics g = this.panel1.CreateGraphics();
                game = new Game(g, mdbChessBookFilePath);
                game.Start(gameSearchDepth, gameSearchSeconds, isApplyChessBook, true);
                label1.Text = "";
            }
        }

        /// <summary>
        /// 悔棋
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                game.UndoMoveStep();
            }
        }

        /// <summary>
        /// 显示隐藏菜单
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            if (this.panel2.Visible)
            {
                this.panel2.Visible = false;
            }
            else
            {
                this.panel2.Visible = true;
            }
        }

        /// <summary>
        /// 读取棋谱
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //隐藏panel2
                this.panel2.Visible = false;
                label1.Text = "";

                //新的一局
                button1_Click(sender, e);

                //打开文件
                OpenFileDialog openFileDialog1 = new OpenFileDialog();
                openFileDialog1.Title = "读取棋谱文件";
                openFileDialog1.Filter = "棋谱文件 Chess Manual(*.pgn)|*.pgn|All File(*.*)|*.*";
                openFileDialog1.InitialDirectory = Application.StartupPath;
                if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    gameMoveList = ChessManual.ReadChessManualFile(openFileDialog1.FileName);
                    gameResultInfo = ChessManual.ReadChessManualResult(openFileDialog1.FileName);

                    foreach (string str in gameMoveList)
                    {
                        label1.Text += str + "\n";
                    }
                    if (label1.Text.Length >= 120)
                    {
                        label1.Text = label1.Text.Substring(label1.Text.Length - 120, 120);//超过长度截断
                    }

                    //提示信息
                    MessageBox.Show("读取棋谱文件完成！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 保存棋谱
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button7_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //隐藏panel2
                this.panel2.Visible = false;

                //保存到文件
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Title = "保存为棋谱文件";
                saveFileDialog1.Filter = "棋谱文件 Chess Manual(*.pgn)|*.pgn|All File(*.*)|*.*";
                saveFileDialog1.InitialDirectory = Application.StartupPath;
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    ChessManual.WriteChessManualFile(saveFileDialog1.FileName,game.gameWinnerResult,game.gameMoveList);

                    //提示信息
                    MessageBox.Show("已成功保存棋谱文件！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 保存到开局库
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button10_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //隐藏panel2
                this.panel2.Visible = false;

                //保存到文件
                SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Title = "保存到开局库";
                saveFileDialog1.Filter = "开局库文件 Access File (*.mdb)|*.mdb|All File(*.*)|*.*";
                saveFileDialog1.InitialDirectory = Application.StartupPath;
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    //操作开局库
                    ChessBook.WriteChessBook(gameMoveList, gameResultInfo, saveFileDialog1.FileName);

                    //提示信息
                    MessageBox.Show("已成功保存到开局库！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        /// <summary>
        /// 批量保存棋谱到开局库
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            //如果处理完成
            if (!backgroundWorker1.IsBusy)
            {
                //隐藏panel2
                this.panel2.Visible = false;

                DialogResult dialogResult=  MessageBox.Show("请选择批量操作的棋谱所在目录", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (dialogResult == DialogResult.OK)
                {
                    //获取文件夹内所有的PGN棋谱文件
                    FolderBrowserDialog folderBrowserDialog1 = new FolderBrowserDialog();
                    folderBrowserDialog1.RootFolder = Environment.SpecialFolder.MyComputer;
                    if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                    {
                        //获取所有棋谱文件到列表
                        List<string> pgnFileList = FileControl.GetDirectoryPGNFile(folderBrowserDialog1.SelectedPath);

                        dialogResult = MessageBox.Show("请选择开局库文件路径", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (dialogResult == DialogResult.OK)
                        {
                            //将棋谱保存到开局库文件
                            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                            saveFileDialog1.Title = "保存到开局库";
                            saveFileDialog1.Filter = "开局库文件 Access File (*.mdb)|*.mdb|All File(*.*)|*.*";
                            saveFileDialog1.InitialDirectory = Application.StartupPath;
                            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                            {
                                //遍历并将棋谱保存到开局库
                                foreach (string file in pgnFileList)
                                {
                                    //获取棋谱信息
                                    List<string> moveList = ChessManual.ReadChessManualFile(file);
                                    string resultInfo = ChessManual.ReadChessManualResult(file);

                                    //保存到开局库
                                    ChessBook.WriteChessBook(moveList, resultInfo, saveFileDialog1.FileName);
                                }

                                //提示信息
                                MessageBox.Show("已成功批量保存到开局库！", "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 关于
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button8_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.ShowDialog();
        }

        //------------------------------------------后台执行----------------------------------------------------

        /// <summary>
        /// 执行线程
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            //人下棋
            gameResultInfo = game.PersonChessDown(mouseDownX, mouseDownY);
            gameMoveList = game.gameMoveList;
        }

        /// <summary>
        /// 线程完毕
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            //滚动显示棋谱
            label1.Text = "";
            foreach (string str in game.gameMoveList)
            {
                label1.Text += str + "\n";
            }
            if (label1.Text.Length >= 120)
            {
                label1.Text = label1.Text.Substring(label1.Text.Length - 120, 120);//超过长度截断
            }

            //如果游戏结束，提示
            if (gameResultInfo != null)
            {
                MessageBox.Show(gameResultInfo, "系统提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// 显示倒计时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            //如果设定了时间
            if (gameSearchSeconds != 0)
            {
                //如果计数器大于1
                if (int.Parse(label2.Text) > 1)
                {
                    //显示计时器
                    label2.Visible = true;
                    //递减计数器
                    label2.Text = (int.Parse(label2.Text) - 1).ToString();
                }
                else
                {
                    //还原计时器
                    label2.Text = gameSearchSeconds.ToString();
                    //关闭计时器
                    timer1.Enabled = false;
                    label2.Visible = false;
                }
            }
            else
            {
                //显示计时器
                label2.Visible = true;
                //递增计时器
                label2.Text = (int.Parse(label2.Text) + 1).ToString();
                //如果处理完成
                if (!backgroundWorker1.IsBusy)
                {
                    //关闭计时器
                    timer1.Enabled = false;
                    label2.Visible = false;
                    //还原计时器
                    label2.Text = "0";
                }
            }
        }
    }
}
