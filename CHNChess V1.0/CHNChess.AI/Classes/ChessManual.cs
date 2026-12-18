using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;//
using System.IO;//

namespace CHNChess.AI
{
    /// <summary>
    /// 棋谱操作类
    /// </summary>
    public class ChessManual
    {
        //--------------------------------------------棋谱文件操作----------------------------------------------

        /// <summary>
        /// 将棋谱信息保存到棋谱文件
        /// </summary>
        /// <param name="saveFilePath">棋谱文件保存到的路径</param>
        /// <param name="gameWinnerResult">游戏比赛结果信息</param>
        /// <param name="gameMoveList">游戏棋谱信息列表</param>
        public static void WriteChessManualFile(string saveFilePath, string gameWinnerResult, List<string> gameMoveList)
        {
            //加入基本信息列表
            List<string> moveList = new List<string>();
            moveList.Add("[Game \"Chinese Chess\"]");
            moveList.Add("[Event \"姚大师中国象棋程序-比赛\"]");
            moveList.Add("[Site \"郑州\"]");
            moveList.Add("[Date \"" + DateTime.Now.ToShortDateString() + "\"]");
            moveList.Add("[Round \"决赛\"]");
            moveList.Add("[RedTeam \"邓州\"]");
            moveList.Add("[Red \"玩家\"]");
            moveList.Add("[BlackTeam \"郑州\"]");
            moveList.Add("[Black  \"姚大师\"]");
            moveList.Add("[Result \"" + gameWinnerResult + "\"]");

            //获取棋谱内容到列表
            int Num = 1;
            for (int i = 0; i < gameMoveList.Count; i++)
            {
                if (i % 2 == 0)
                {
                    moveList.Add(Num + "." + gameMoveList[i].Substring(3));
                    Num++;
                }
                else
                {
                    moveList.Add("  " + gameMoveList[i].Substring(3));
                }
            }

            //保存到二进制文件
            using (StreamWriter sw = File.CreateText(saveFilePath))
            {
                foreach (string str in moveList)
                {
                    sw.WriteLine(str);
                }
            }
        }

        /// <summary>
        /// 读取棋谱文件内容到棋谱列表
        /// </summary>
        /// <param name="openFilePath">二进制棋谱文件路径</param>
        /// <returns>返回：游戏棋谱列表</returns>
        public static List<string> ReadChessManualFile(string openFilePath)
        {
            List<string> gameMoveList = new List<string>();

            //打开文件
            string chessManual = "";
            using (StreamReader sr = File.OpenText(openFilePath))
            {
                chessManual = sr.ReadToEnd();
            }

            //格式化字符串
            chessManual = chessManual.Substring(chessManual.LastIndexOf("]") + 1);//截取内容
            chessManual = System.Text.RegularExpressions.Regex.Replace(chessManual, "[0-9]", "");//清除数字
            chessManual = System.Text.RegularExpressions.Regex.Replace(chessManual, @"\{[^\}]+\}", "");//清除{}内注释
            chessManual = chessManual.Replace("\r", "");//清除回车
            chessManual = chessManual.Replace("\n", "");//清除换行
            chessManual = chessManual.Replace(" ", "");//清除空格
            string[] sArray = chessManual.Split('.');

            //读取棋谱到列表
            for (int i = 0; i < sArray.Length; i++)
            {
                if (sArray[i].Length >= 8)
                {
                    string redStep = sArray[i].Substring(0, 4);
                    string blackStep = sArray[i].Substring(4, 4);

                    gameMoveList.Add("PS：" + redStep);
                    gameMoveList.Add("AI：" + blackStep);
                }
            }

            return gameMoveList;
        }

        /// <summary>
        /// 读取棋谱文件比赛结果
        /// </summary>
        /// <param name="openFilePath">二进制棋谱文件路径</param>
        /// <returns>返回：游戏比赛结果</returns>
        public static string ReadChessManualResult(string openFilePath)
        {
            string gameWinnerResult = "*";

            //打开文件
            using (StreamReader sr = File.OpenText(openFilePath))
            {
                String input;
                while ((input = sr.ReadLine()) != null)
                {
                    //如果包含比赛结果信息，则截取出比赛结果信息
                    if (input.LastIndexOf("Result") > -1)
                    {
                        gameWinnerResult = input.Substring(input.IndexOf("\"") + 1, (input.LastIndexOf("\"") - input.IndexOf("\"") - 1)).Trim();//截取比赛结果信息
                    }
                }
            }

            return gameWinnerResult;
        }


        //--------------------------------------------棋谱信息与移动信息转化----------------------------------------------

        /// <summary>
        /// 将移动坐标以棋谱棋步信息形式输出
        /// </summary>
        /// <param name="move">移动坐标</param>
        /// <returns>返回：棋谱走法</returns>
        public static string WriteChessManualStep(Move move)
        {
            //当前棋子及阵营
            Chess chess = ChessBoard.arrChessBoard[move.EndPoint.X, move.EndPoint.Y];
            Team team = ChessMan.TeamOfChess(chess);

            //【获取棋子名字】
            string chessName = null;
            switch (chess)
            {
                case (Chess.RedShuai):
                    chessName = "帅";
                    break;
                case (Chess.BlackJiang):
                    chessName = "将";
                    break;
                case (Chess.RedShi):
                    chessName = "仕";
                    break;
                case (Chess.BlackShi):
                    chessName = "士";
                    break;
                case (Chess.RedXiang):
                    chessName = "相";
                    break;
                case (Chess.BlackXiang):
                    chessName = "象";
                    break;
                case (Chess.RedBing):
                    chessName = "兵";
                    break;
                case (Chess.BlackZu):
                    chessName = "卒";
                    break;
                case (Chess.RedJv):
                case (Chess.BlackJv):
                    chessName = "车";
                    break;
                case (Chess.RedMa):
                case (Chess.BlackMa):
                    chessName = "马";
                    break;
                case (Chess.RedPao):
                case (Chess.BlackPao):
                    chessName = "炮";
                    break;
            }

            //【获取老将位置】
            //根据阵营获取老将类型
            Chess teamJiang = Chess.RedShuai;
            if (team == Team.Black)
            {
                teamJiang = Chess.BlackJiang;
            }

            //扫描棋盘找出老将所在位置
            Point point = new Point();
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    //如果某个坐标值与老将的枚举值一致，则把位置记录在Point中
                    if (ChessBoard.arrChessBoard[i, j] == teamJiang)
                    {
                        point.X = i;
                        point.Y = j;
                        break;
                    }
                }
            }

            //【获取棋子走法信息】
            string chessManualStep = null;

            //----------------------------------------------起始走法信息-------------------------------------------------------     
            //扫描棋盘起始位置Y轴上两个方向一共有多少个相同的棋子
            int otherChessCount = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 0, chess) + GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 11, chess);
            if (move.EndPoint.Y == move.StartPoint.Y)//平移后棋子位置不在Y轴，要仍要增加这个棋子的计数
            {
                otherChessCount++;
            }

            //如果有三个兵
            if (otherChessCount == 3 && (chessName == "兵" || chessName == "卒"))
            {
                int count = 0;
                if (point.Y >= 8)//老将在下位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 0, chess);//向上查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }
                else if (point.Y <= 3)//老将在上位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 11, chess);//向下查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }

                //获取信息
                if (count == 1)
                {
                    //前
                    chessManualStep = "前" + chessName;
                }
                else if (count == 2)
                {
                    //中
                    chessManualStep = "中" + chessName;
                }
                else if (count == 3)
                {
                    //中
                    chessManualStep = "后" + chessName;
                }

            }
            //如果有大于三个兵
            else if (otherChessCount > 3 && (chessName == "兵" || chessName == "卒"))
            {
                int count = 0;
                if (point.Y >= 8)//老将在下位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 0, chess);//向上查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }
                else if (point.Y <= 3)//老将在上位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 11, chess);//向下查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }

                //获取信息
                if (count == 1)
                {
                    //一
                    chessManualStep = "一" + chessName;
                }
                else if (count == 2)
                {
                    //二
                    chessManualStep = "二" + chessName;
                }
                else if (count == 3)
                {
                    //三
                    chessManualStep = "三" + chessName;
                }
                else if (count == 4)
                {
                    //四
                    chessManualStep = "四" + chessName;
                }
                else if (count == 5)
                {
                    //五
                    chessManualStep = "五" + chessName;
                }
            }
            //如果有两个，但不是士象的棋子
            else if (otherChessCount == 2 && (chessName != "仕" && chessName != "士" && chessName != "相" && chessName != "象"))
            {
                int count = 0;
                if (point.Y >= 8)//老将在下位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 0, chess);//向上查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }
                else if (point.Y <= 3)//老将在上位
                {
                    count = GetYPostionCount(move.StartPoint.X, move.StartPoint.Y, 11, chess);//向下查数量
                    if (move.EndPoint.Y == move.StartPoint.Y)//平移只有一个棋子，但是要增加计数
                    {
                        count++;
                    }
                }

                //获取信息
                if (count == 1)
                {
                    //前
                    chessManualStep = "前" + chessName;
                }
                else if (count == 2)
                {
                    //后
                    chessManualStep = "后" + chessName;
                }
            }
            //除了上边描述情况的一般棋子
            else
            {
                //基础走法信息
                if (team == Team.Red)
                {
                    chessManualStep = chessName + NumToString(team, 10 - move.StartPoint.X);
                }
                else if (team == Team.Black)
                {
                    chessManualStep = chessName + NumToString(team, move.StartPoint.X);
                }
            }

            //----------------------------------------------落子走法信息-------------------------------------------------------
            //直行棋子走法信息
            if (chessName == "车" || chessName == "炮" || chessName == "兵" || chessName == "卒" || chessName == "帅" || chessName == "将")
            {
                //如果只有平移，判断为平
                if (move.EndPoint.Y == move.StartPoint.Y)
                {
                    //平
                    if (team == Team.Red)
                    {
                        chessManualStep += "平" + NumToString(team, 10 - move.EndPoint.X);
                    }
                    else
                    {
                        chessManualStep += "平" + NumToString(team, move.EndPoint.X);
                    }
                }
                //如果上位棋子（由老将位置确定）向下移动，或下位棋子（由老将位置确定）向上移动，判断为进
                else if ((move.EndPoint.Y > move.StartPoint.Y && point.Y <= 3) || (move.EndPoint.Y < move.StartPoint.Y && point.Y >= 8))
                {
                    //进
                    chessManualStep += "进" + NumToString(team, Math.Abs(move.EndPoint.Y - move.StartPoint.Y));
                }
                //如果上位棋子（由老将位置确定）向上移动，或下位棋子（由老将位置确定）向下移动，判断为退
                else if ((move.EndPoint.Y > move.StartPoint.Y && point.Y >= 8) || (move.EndPoint.Y < move.StartPoint.Y && point.Y <= 3))
                {
                    //退
                    chessManualStep += "退" + NumToString(team, Math.Abs(move.EndPoint.Y - move.StartPoint.Y));
                }
            }
            //斜行棋子走法信息
            else if (chessName == "仕" || chessName == "士" || chessName == "相" || chessName == "象" || chessName == "马")
            {
                //如果上位棋子（由老将位置确定）向下移动，或下位棋子（由老将位置确定）向上移动，判断为进
                if ((move.EndPoint.Y > move.StartPoint.Y && point.Y <= 3) || (move.EndPoint.Y < move.StartPoint.Y && point.Y >= 8))
                {
                    //进
                    if (team == Team.Red)
                    {
                        chessManualStep += "进" + NumToString(team, 10 - move.EndPoint.X);
                    }
                    else
                    {
                        chessManualStep += "进" + NumToString(team, move.EndPoint.X);
                    }
                }
                //如果上位棋子（由老将位置确定）向上移动，或下位棋子（由老将位置确定）向下移动，判断为退
                else if ((move.EndPoint.Y > move.StartPoint.Y && point.Y >= 8) || (move.EndPoint.Y < move.StartPoint.Y && point.Y <= 3))
                {
                    //退
                    if (team == Team.Red)
                    {
                        chessManualStep += "退" + NumToString(team, 10 - move.EndPoint.X);
                    }
                    else
                    {
                        chessManualStep += "退" + NumToString(team, move.EndPoint.X);
                    }
                }
            }

            return chessManualStep;
        }

        /// <summary>
        /// 读取棋谱棋步信息，在棋盘中确定移动坐标
        /// </summary>
        /// <param name="strManual">棋谱内容</param>
        /// <param name="arrChessBoard">棋盘数组</param>
        /// <returns>返回：移动坐标</returns>
        public static Move ReadChessManualStep(string strManual)
        {
            Move move = new Move();
            Team team = Team.Red;

            //去除字符串空格
            strManual = strManual.Replace(" ", "").Trim();

            //获取棋子
            if (strManual.LastIndexOf("１") > -1 || strManual.LastIndexOf("２") > -1 || strManual.LastIndexOf("３") > -1 || strManual.LastIndexOf("４") > -1 || strManual.LastIndexOf("５") > -1 || strManual.LastIndexOf("６") > -1 || strManual.LastIndexOf("７") > -1 || strManual.LastIndexOf("８") > -1 || strManual.LastIndexOf("９") > -1 || strManual.LastIndexOf("０") > -1)
            {
                if (strManual.LastIndexOf("将") > -1)
                {
                    move.MChess = Chess.BlackJiang;
                }
                else if (strManual.LastIndexOf("士") > -1)
                {
                    move.MChess = Chess.BlackShi;
                }
                else if (strManual.LastIndexOf("象") > -1)
                {
                    move.MChess = Chess.BlackXiang;
                }
                else if (strManual.LastIndexOf("卒") > -1)
                {
                    move.MChess = Chess.BlackZu;
                }
                else if (strManual.LastIndexOf("车") > -1)
                {
                    move.MChess = Chess.BlackJv;
                }
                else if (strManual.LastIndexOf("马") > -1)
                {
                    move.MChess = Chess.BlackMa;
                }
                else if (strManual.LastIndexOf("炮") > -1)
                {
                    move.MChess = Chess.BlackPao;
                }

                //设置阵营
                team = Team.Black;
            }
            else
            {
                if (strManual.LastIndexOf("帅") > -1)
                {
                    move.MChess = Chess.RedShuai;
                }
                else if (strManual.LastIndexOf("仕") > -1)
                {
                    move.MChess = Chess.RedShi;
                }
                else if (strManual.LastIndexOf("相") > -1)
                {
                    move.MChess = Chess.RedXiang;
                }
                else if (strManual.LastIndexOf("兵") > -1)
                {
                    move.MChess = Chess.RedBing;
                }
                else if (strManual.LastIndexOf("车") > -1)
                {
                    move.MChess = Chess.RedJv;
                }
                else if (strManual.LastIndexOf("马") > -1)
                {
                    move.MChess = Chess.RedMa;
                }
                else if (strManual.LastIndexOf("炮") > -1)
                {
                    move.MChess = Chess.RedPao;
                }

                //设置阵营
                team = Team.Red;
            }

            //【获取老将位置】
            //根据阵营获取老将类型
            Chess teamJiang = Chess.RedShuai;
            if (team == Team.Black)
            {
                teamJiang = Chess.BlackJiang;
            }
            //扫描棋盘找出老将所在位置
            Point point = new Point();
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    //如果某个坐标值与老将的枚举值一致，则把位置记录在Point中
                    if (ChessBoard.arrChessBoard[i, j] == teamJiang)
                    {
                        point.X = i;
                        point.Y = j;
                        break;
                    }
                }
            }

            //----------------------------------------------起始走法信息-------------------------------------------------------  
            //获取所有当前相同棋子
            Point[] chessPoint = new Point[5];
            int chessCount = 0;
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    //遍历棋盘，获取当前棋子可能的位置（可为双子中任意一个）
                    if (ChessBoard.arrChessBoard[i, j] == move.MChess && move.MChess != Chess.NoneChess)
                    {
                        chessPoint[chessCount].X = i;
                        chessPoint[chessCount].Y = j;
                        chessCount++;
                    }
                }
            }

            //判断棋子位置
            if (point.Y >= 8 && strManual.Length == 4)//老将在下位
            {
                if (strManual.Substring(0, 1) == "一" || strManual.Substring(0, 1) == "前")
                {
                    move.StartPoint.X = chessPoint[0].X;
                    move.StartPoint.Y = chessPoint[0].Y;
                }
                else if (strManual.Substring(0, 1) == "二" || strManual.Substring(0, 1) == "中" || (chessPoint.Length == 2 && strManual.Substring(0, 1) == "后"))
                {
                    move.StartPoint.X = chessPoint[1].X;
                    move.StartPoint.Y = chessPoint[1].Y;
                }
                else if (strManual.Substring(0, 1) == "三" || (chessPoint.Length == 3 && strManual.Substring(0, 1) == "后"))
                {
                    move.StartPoint.X = chessPoint[2].X;
                    move.StartPoint.Y = chessPoint[2].Y;
                }
                else if (strManual.Substring(0, 1) == "四")
                {
                    move.StartPoint.X = chessPoint[3].X;
                    move.StartPoint.Y = chessPoint[3].Y;
                }
                else if (strManual.Substring(0, 1) == "五")
                {
                    move.StartPoint.X = chessPoint[4].X;
                    move.StartPoint.Y = chessPoint[4].Y;
                }
                else
                {
                    int m = StringToNum(team, strManual.Substring(1, 1));
                    //红色阵营坐标从右开始，需要纠正坐标系
                    if (team == Team.Red)
                    {
                        m = 10 - m;
                    }

                    for (int i = 1; i <= 9; i++)
                    {
                        for (int j = 1; j <= 10; j++)
                        {
                            //遍历棋盘，获取当前棋子可能的位置（可为双子中任意一个）
                            if (ChessBoard.arrChessBoard[i, j] == move.MChess)
                            {
                                //获取棋谱描述的X坐标,如果和当前坐标一致，即可判断出该棋子移动开始点
                                if (i == m)
                                {
                                    move.StartPoint.X = i;
                                    move.StartPoint.Y = j;
                                }
                            }
                        }
                    }
                }
            }
            else if (point.Y <= 3 && strManual.Length == 4)//老将在上位
            {
                if (strManual.Substring(0, 1) == "一" || strManual.Substring(0, 1) == "前")
                {
                    move.StartPoint.X = chessPoint[chessPoint.Length - 0].X;
                    move.StartPoint.Y = chessPoint[chessPoint.Length - 0].Y;
                }
                else if (strManual.Substring(0, 1) == "二" || strManual.Substring(0, 1) == "中" || (chessPoint.Length == 2 && strManual.Substring(0, 1) == "后"))
                {
                    move.StartPoint.X = chessPoint[chessPoint.Length - 1].X;
                    move.StartPoint.Y = chessPoint[chessPoint.Length - 1].Y;
                }
                else if (strManual.Substring(0, 1) == "三" || (chessPoint.Length == 3 && strManual.Substring(0, 1) == "后"))
                {
                    move.StartPoint.X = chessPoint[chessPoint.Length - 2].X;
                    move.StartPoint.Y = chessPoint[chessPoint.Length - 2].Y;
                }
                else if (strManual.Substring(0, 1) == "四")
                {
                    move.StartPoint.X = chessPoint[chessPoint.Length - 3].X;
                    move.StartPoint.Y = chessPoint[chessPoint.Length - 3].Y;
                }
                else if (strManual.Substring(0, 1) == "五")
                {
                    move.StartPoint.X = chessPoint[chessPoint.Length - 4].X;
                    move.StartPoint.Y = chessPoint[chessPoint.Length - 4].Y;
                }
                else
                {
                    int m = StringToNum(team, strManual.Substring(1, 1));
                    //红色阵营坐标从右开始，需要纠正坐标系
                    if (team == Team.Red)
                    {
                        m = 10 - m;
                    }
                    for (int i = 1; i <= 9; i++)
                    {
                        for (int j = 1; j <= 10; j++)
                        {
                            //遍历棋盘，获取当前棋子可能的位置
                            if (ChessBoard.arrChessBoard[i, j] == move.MChess)
                            {
                                //获取棋谱描述的X坐标,如果和当前坐标一致，即可判断出该棋子移动开始点
                                if (i == m)
                                {
                                    move.StartPoint.X = i;
                                    move.StartPoint.Y = j;
                                }
                            }
                        }
                    }
                }
            }

            //----------------------------------------------落子走法信息-------------------------------------------------------
            //直线走法获取
            string strTo = strManual.Substring(2, 1);
            int n = StringToNum(team, strManual.Substring(3, 1));
            //直行棋子走法
            if (move.MChess == Chess.RedJv || move.MChess == Chess.BlackJv || move.MChess == Chess.RedPao || move.MChess == Chess.BlackPao || move.MChess == Chess.RedShuai || move.MChess == Chess.BlackJiang || move.MChess == Chess.RedBing || move.MChess == Chess.BlackZu)
            {
                //棋子平移
                if (strTo == "平")
                {
                    //红色阵营坐标从右开始，需要纠正坐标系
                    if (team == Team.Red)
                    {
                        n = 10 - n;
                    }

                    //确定X轴走法坐标，Y轴平移
                    move.EndPoint.X = n;
                    move.EndPoint.Y = move.StartPoint.Y;
                }
                //老将在上位棋子进移，老将在下位棋子退移，则X轴平移、Y轴增加步数
                else if ((strTo == "进" && point.Y <= 3) || (strTo == "退" && point.Y >= 8))
                {
                    move.EndPoint.X = move.StartPoint.X;
                    move.EndPoint.Y = move.StartPoint.Y + n;
                }
                //老将在下位棋子进移，老将在上位棋子退移，则X轴平移、Y轴减少步长
                else if ((strTo == "进" && point.Y >= 8) || (strTo == "退" && point.Y <= 3))
                {
                    move.EndPoint.X = move.StartPoint.X;
                    move.EndPoint.Y = move.StartPoint.Y - n;
                }
            }
            //斜行棋子走法
            else if (move.MChess == Chess.RedShi || move.MChess == Chess.BlackShi || move.MChess == Chess.RedXiang || move.MChess == Chess.BlackXiang || move.MChess == Chess.RedMa || move.MChess == Chess.BlackMa)
            {
                //红色阵营坐标从右开始，需要纠正坐标系
                if (team == Team.Red)
                {
                    n = 10 - n;
                }

                //确定X轴走法坐标
                move.EndPoint.X = n;

                //老将在上位棋子进移，老将在下位棋子退移，则根据棋子类别确定走法坐标
                if ((strTo == "进" && point.Y <= 3) || (strTo == "退" && point.Y >= 8))
                {
                    switch (strManual.Substring(0, 1))
                    {
                        case ("士"):
                            {
                                //Y轴增加1个步长
                                move.EndPoint.Y = move.StartPoint.Y + 1;
                                break;
                            }
                        case ("象"):
                            {
                                //Y轴增加2个步长
                                move.EndPoint.Y = move.StartPoint.Y + 2;
                                break;
                            }
                        case ("马"):
                            {
                                //如果马横卧，则Y轴增加2个步长
                                if (Math.Abs(move.EndPoint.X - move.StartPoint.X) == 1)
                                {
                                    move.EndPoint.Y = move.StartPoint.Y + 2;
                                }
                                //如果马竖卧，则Y轴增加1个步长
                                else if (Math.Abs(move.EndPoint.X - move.StartPoint.X) == 2)
                                {
                                    move.EndPoint.Y = move.StartPoint.Y + 1;
                                }
                                break;
                            }
                    }
                }
                //老将在下位棋子进移，老将在上位棋子退移，则根据棋子类别确定走法坐标
                else if ((strTo == "进" && point.Y >= 8) || (strTo == "退" && point.Y <= 3))
                {

                    switch (strManual.Substring(0, 1))
                    {
                        case ("士"):
                            {
                                //Y轴减小1个步长
                                move.EndPoint.Y = move.StartPoint.Y - 1;
                                break;
                            }
                        case ("象"):
                            {
                                //Y轴减小2个步长
                                move.EndPoint.Y = move.StartPoint.Y - 2;
                                break;
                            }
                        case ("马"):
                            {
                                //如果马横卧，则Y轴减小2个步长
                                if (Math.Abs(move.EndPoint.X - move.StartPoint.X) == 1)
                                {
                                    move.EndPoint.Y = move.StartPoint.Y - 2;
                                }
                                //如果马竖卧，则Y轴减小1个步长
                                else if (Math.Abs(move.EndPoint.X - move.StartPoint.X) == 2)
                                {
                                    move.EndPoint.Y = move.StartPoint.Y - 1;
                                }
                                break;
                            }
                    }
                }
            }
            return move;
        }

        /// <summary>
        /// 检索指定棋子到Y轴结束位置之间同类棋子数量【方法】
        /// </summary>
        /// <param name="startX">指定棋子的X坐标</param>
        /// <param name="startY">指定棋子的Y坐标</param>
        /// <param name="endY">Y坐标检索的结束点</param>
        /// <param name="chess">指定棋子</param>
        /// <returns>返回：检索出同类棋子数量</returns>
        private static int GetYPostionCount(int startX, int startY, int endY, Chess chess)
        {
            int chessCount = 0;//另外一个棋子
            if (endY > startY)
            {
                for (int y = startY; y <= endY; y++)
                {
                    if (ChessBoard.arrChessBoard[startX, y] == chess)
                    {
                        //存在棋子的数量
                        chessCount++;
                    }
                }
            }
            else
            {
                for (int y = endY; y <= startY; y++)
                {
                    if (ChessBoard.arrChessBoard[startX, y] == chess)
                    {
                        //存在棋子的数量
                        chessCount++;
                    }
                }
            }
            return chessCount;
        }

        /// <summary>
        /// 根据阵营和数字输出数字字符串【方法】
        /// </summary>
        /// <param name="team">所属阵营</param>
        /// <param name="number">数字</param>
        /// <returns>返回：按照阵营输出数字字符串</returns>
        private static string NumToString(Team team, int number)
        {
            //如果是红棋子，则按照中文格式输出
            if (team == Team.Red)
            {
                switch (number)
                {
                    case 1:
                        return "一";
                    case 2:
                        return "二";
                    case 3:
                        return "三";
                    case 4:
                        return "四";
                    case 5:
                        return "五";
                    case 6:
                        return "六";
                    case 7:
                        return "七";
                    case 8:
                        return "八";
                    case 9:
                        return "九";
                    case 0:
                        return "零";
                }
            }
            else
            {
                switch (number)
                {
                    case 1:
                        return "１";
                    case 2:
                        return "２";
                    case 3:
                        return "３";
                    case 4:
                        return "４";
                    case 5:
                        return "５";
                    case 6:
                        return "６";
                    case 7:
                        return "７";
                    case 8:
                        return "８";
                    case 9:
                        return "９";
                    case 0:
                        return "０";
                }
            }
            return null;
        }

        /// <summary>
        /// 根据阵营和数字字符串输出数字【方法】
        /// </summary>
        /// <param name="team">所属阵营</param>
        /// <param name="strNumber">数字字符串</param>
        /// <returns>返回：按照阵营输出数字</returns>
        private static int StringToNum(Team team, string strNumber)
        {
            //如果是红棋子，则按照中文格式输出
            if (team == Team.Red)
            {
                switch (strNumber)
                {
                    case ("一"):
                        return 1;
                    case ("二"):
                        return 2;
                    case ("三"):
                        return 3;
                    case ("四"):
                        return 4;
                    case ("五"):
                        return 5;
                    case ("六"):
                        return 6;
                    case ("七"):
                        return 7;
                    case ("八"):
                        return 8;
                    case ("九"):
                        return 9;
                    case ("零"):
                        return 0;
                }
            }
            else
            {
                switch (strNumber)
                {
                    case ("１"):
                        return 1;
                    case ("２"):
                        return 2;
                    case ("３"):
                        return 3;
                    case ("４"):
                        return 4;
                    case ("５"):
                        return 5;
                    case ("６"):
                        return 6;
                    case ("７"):
                        return 7;
                    case ("８"):
                        return 8;
                    case ("９"):
                        return 9;
                    case ("０"):
                        return 0;
                }
            }
            return 0;
        }
    }
}