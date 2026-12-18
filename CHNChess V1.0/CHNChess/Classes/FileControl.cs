using System;
using System.Collections.Generic;
using System.Text;
using System.Data.OleDb;//
using System.Data;//
using System.IO;//

namespace CHNChess
{
    /// <summary>
    /// 文件操作
    /// </summary>
    public class FileControl
    {
        /// <summary>
        /// 创建文本到文件
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <param name="list">写入的行内容</param>
        public static void WriteFile(string path, List<string> list)
        {
            using (StreamWriter sw = File.CreateText(path))
            {
                foreach (string str in list)
                {
                    sw.WriteLine(str);
                }
            }
        }

        /// <summary>
        /// 读取文件中的文本到List<string>
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <returns>返回文本内容到List<string>中</returns>
        public static List<string> ReadFile(string path)
        {
            List<string> list = new List<string>();
            using (StreamReader sr = File.OpenText(path))
            {
                String input;
                while ((input = sr.ReadLine()) != null)
                {
                    list.Add(input);
                }
            }
            return list;
        }

        /// <summary>
        /// 读取文件中的一条文本
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <returns>返回文本内容到string</returns>
        public static string ReadOneLine(string path)
        {
            using (StreamReader sr = File.OpenText(path))
            {
                String input;
                input = sr.ReadLine();
                return input;
            }
        }

        /// <summary>
        /// 遍历文件夹内所有pgn格式文件
        /// </summary>
        /// <param name="sourceDirectory">文件夹路径</param>
        /// <returns></returns>
        public static List<string> GetDirectoryPGNFile(string sourceDirectory)
        {
            List<string> pgnFileList = new List<string>();

            //遍历获取所有文件
            DirectoryInfo diSource = new DirectoryInfo(sourceDirectory);
            foreach (FileInfo fi in diSource.GetFiles())
            {
                string extension = Path.GetExtension(fi.FullName);
                if (extension.Trim().ToLower() == ".pgn")
                {
                    pgnFileList.Add(fi.FullName);
                }
            }

            return pgnFileList;
        }

        /// <summary>
        /// 删除指定文件
        /// </summary>
        /// <param name="path">文件路径</param>
        public static void DeleteFile(string path)
        {
            File.Delete(path);
        }
    }
}