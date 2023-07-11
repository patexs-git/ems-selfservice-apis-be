using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;

namespace SelfService.Integration.Repositories.BpmRepository
{
    public static class LogWriter1
    {

        private static string GetFileName()
        {
            var m_exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\logs\\";
            var res = m_exePath + $"log_bpm_{DateTime.Now.ToString("yyyy_MM_dd", new CultureInfo("en-GB"))}.txt";

            //check folder exists
            if (!Directory.Exists(m_exePath))
            {
                Directory.CreateDirectory(m_exePath);
            }

            return res;
        }

        public static void LogWrite(string logMessage, string method, string extraInfo)
        {

            try
            {
                using (StreamWriter w = File.AppendText(GetFileName()))
                {
                    Log(logMessage, method, extraInfo, w);
                }
            }
            catch (Exception ex)
            {
                ///do nothing
            }
        }
        //public static void LogStatisticsWrite(string logMessage)
        //{

        //    try
        //    {
        //        using (StreamWriter w = File.AppendText(GetFileName()))
        //        {
        //            LogStatistics(logMessage, w);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ///do nothing
        //    }
        //}

        private static void Log(string logMessage, string method, string extraInfo, TextWriter txtWriter)
        {
            try
            {
                txtWriter.Write("\r\nLog Entry : ");
                txtWriter.WriteLine("{0} ", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", new CultureInfo("en-GB")));
                txtWriter.WriteLine(" Method :{0}", method);
                txtWriter.WriteLine(" Extra :{0}", extraInfo);
                //txtWriter.WriteLine(" HTTP Code :{0}", http_code);
                txtWriter.WriteLine(" Message :{0}", logMessage);
                txtWriter.WriteLine("-------------------------------");
            }
            catch (Exception ex)
            {
                ///do nothing
            }
        }

        //private static void LogStatistics(string logMessage, TextWriter txtWriter)
        //{
        //    try
        //    {
        //        txtWriter.Write("\r\nStatistics Entry : ");
        //        txtWriter.WriteLine("{0} ", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", new CultureInfo("en-GB")));
        //        txtWriter.WriteLine(" Message :{0}", logMessage);
        //        txtWriter.WriteLine("-------------------------------");
        //    }
        //    catch (Exception ex)
        //    {
        //        ///do nothing
        //    }
        //}


    }
}
