using System;
using System.Collections.Generic;
using System.Text;
using System.Data;//
using System.Data.OleDb;//

namespace CHNChess.AI
{
    /// <summary>
    /// 开局库类
    /// </summary>
    public class ChessBook
    {
        /// <summary>
        /// 获取开局库中对应的最佳移动方式
        /// </summary>
        /// <param name="personMove">玩家移动信息</param>
        /// <param name="mdbChessBookFilePath">开局库文件路径</param>
        /// <returns>返回：对应的移动方式</returns>
        public static Move GetChessBookBestMove(Move personMove, string mdbChessBookFilePath)
        {
            //定义默认为空的返回信息
            Move chessBestMove = new Move();
            chessBestMove.MChess = Chess.NoneChess;

            //将移动信息转换为棋谱棋步信息
            string redChessStep = ChessManual.WriteChessManualStep(personMove);

            //查询相对应最佳的（按获胜次数最多，使用频率最多排序）棋步列表
            string SQL = "SELECT 黑方棋步 FROM ChessManual WHERE(红方棋步 = '" + redChessStep.Trim() + "')ORDER BY 胜率评估 DESC, 使用频率 DESC";
            List<string> blackChessStepList = GetValueList(SQL, mdbChessBookFilePath);

            if (blackChessStepList != null)
            {
                //遍历棋步信息列表，如果允许移动则返回最佳移动列表
                foreach (string blackChessStep in blackChessStepList)
                {
                    //将棋谱棋步转化为移动坐标信息
                    Move moveInfo = ChessManual.ReadChessManualStep(blackChessStep);

                    //如果允许移动则跳出循环，返回最佳的移动信息
                    if (ChessRules.ValidAllowMove(moveInfo.StartPoint, moveInfo.EndPoint))
                    {
                        chessBestMove = moveInfo;
                        break;
                    }
                }
            }

            return chessBestMove;
        }

        /// <summary>
        /// 将游戏半部棋谱信息与比赛信息写入开局库
        /// </summary>
        /// <param name="gameMoveList">游戏棋谱列表</param>
        /// <param name="gameWinnerResult">游戏比赛结果</param>
        /// <param name="mdbChessBookFilePath">开局库文件路径</param>
        public static void WriteChessBook(List<string> gameMoveList, string gameWinnerResult, string mdbChessBookFilePath)
        {
            //缓存上次输入的红方棋步ID
            int redChessStepID = 0;

            //遍历半部棋谱信息与比赛信息到开局库
            for (int i = 0; i < gameMoveList.Count/2; i++)
            {
                //----------------------------红方棋子信息输入-----------------------------
                if (i % 2 == 0)
                {
                    string redChessStep = gameMoveList[i].Substring(3);

                    //查询是否存在棋步
                    string SQL = "SELECT COUNT(*) FROM M_RED WHERE(红方棋步 = '" + redChessStep.Trim() + "')";
                    int count = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                    //如果不存在则插入到新记录
                    if (count <= 0)
                    {
                        //插入
                        SQL = "INSERT INTO M_RED (红方棋步) VALUES ('" + redChessStep.Trim() + "')";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }

                    //查询当前棋步ID到缓存信息中
                    SQL = "SELECT R_ID FROM M_RED WHERE(红方棋步 = '" + redChessStep.Trim() + "')";
                    redChessStepID = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));
                }
                //----------------------------黑方棋子信息输入-----------------------------
                else
                {
                    string blackChessStep = gameMoveList[i].Substring(3);

                    //查询是否存在棋步
                    string SQL = "SELECT COUNT(*) FROM M_BLACK WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                    int count = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                    //如果不存在棋步则插入到新记录
                    if (count <= 0)
                    {
                        //插入
                        SQL = "INSERT INTO M_BLACK (黑方棋步,R_ID) VALUES ('" + blackChessStep.Trim() + "'," + redChessStepID.ToString() + ")";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }
                    //如果存在则增加使用频率
                    else
                    {
                        //获取当前使用频率
                        SQL = "SELECT 使用频率 FROM M_BLACK WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        int rate= int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                        //增加一次
                        rate++;

                        //更新使用频率记录
                        SQL = "UPDATE  M_BLACK SET 使用频率 = " + rate.ToString() + " WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }


                    //判断胜负信息，并将信息分别存储在开局库中
                    if (gameWinnerResult == "1-0")
                    {
                        //获取当前输的次数
                        SQL = "SELECT 失败 FROM M_BLACK WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        int lost = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                        //增加一次
                        lost++;

                        //黑输,更新输的次数
                        SQL = "UPDATE  M_BLACK SET 失败 = " + lost.ToString() + " WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }
                    else if (gameWinnerResult == "0-1")
                    {
                        //获取当前胜的次数
                        SQL = "SELECT 胜利 FROM M_BLACK WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        int win = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                        //增加一次
                        win++;

                        //黑胜,更新胜的次数
                        SQL = "UPDATE  M_BLACK SET 胜利 = " + win.ToString() + " WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }
                    else
                    {
                        //获取当前和的次数
                        SQL = "SELECT 平局 FROM M_BLACK WHERE(黑方棋步 = '" + blackChessStep.Trim() + "') AND(R_ID = " + redChessStepID.ToString() + ")";
                        int tied = int.Parse(GetFirstValue(SQL, mdbChessBookFilePath));

                        //增加一次
                        tied++;

                        //和棋,更新和的次数
                        SQL = "UPDATE  M_BLACK SET 平局 = "+ tied.ToString() + " WHERE(黑方棋步 = '"+ blackChessStep.Trim() + "') AND(R_ID = "+ redChessStepID.ToString() + ")";
                        RunSQLCommand(SQL, mdbChessBookFilePath);
                    }
                }
            }
        }

        /// <summary>
        /// 返回SQL查询的第一行第一列【方法】
        /// </summary>
        /// <param name="sqlText">SQL语句</param>
        /// <param name="mdbFilePath">数据库路径</param>
        /// <returns>返回：获取的查询结果列表</returns>
        private static string GetFirstValue(string sqlText, string mdbFilePath)
        {
            string strchar = "";
            OleDbConnection con= new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + mdbFilePath);
            OleDbCommand cmd = con.CreateCommand();
            cmd.CommandText = sqlText;
            try
            {
                con.Open();
                strchar = cmd.ExecuteScalar().ToString();
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
            return strchar;
        }

        /// <summary>
        /// 返回SQL查询结果到列表【方法】
        /// </summary>
        /// <param name="sqlText">SQL语句</param>
        /// <param name="mdbFilePath">数据库路径</param>
        /// <returns>返回：获取的查询结果列表</returns>
        private static List<String> GetValueList(string sqlText, string mdbFilePath)
        {
            List<string> allList = new List<string>();
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + mdbFilePath);
            OleDbCommand cmd = con.CreateCommand();
            cmd.CommandText = sqlText;
            try
            {
                con.Open();
                OleDbDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    allList.Add(reader[0].ToString());
                }
            }
            catch
            {
                return null;
            }
            finally
            {
                con.Close();
            }
            return allList;
        }

        /// <summary>
        /// 执行SQL查询语句【方法】
        /// </summary>
        /// <param name="sqlText">SQL语句</param>
        /// <param name="mdbFilePath">数据库路径</param>
        private static void RunSQLCommand(string sqlText, string mdbFilePath)
        {
            OleDbConnection con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + mdbFilePath);
            OleDbCommand cmd = con.CreateCommand();
            cmd.CommandText = sqlText;
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch
            { }
            finally
            {
                con.Close();
            }
        }
    }
}
