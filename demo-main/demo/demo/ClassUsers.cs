using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    internal class ClassUsers
    {
        static public bool Avtorization(string log, string pass)
        {
            try
            {
                MyConnection.mycommand.CommandText = $@"Select idRoll from demo2.users where login ='{log}' and password='{pass}'";
                object rezult = MyConnection.mycommand.ExecuteScalar();
                if(rezult!=null)
                {
                    MyConnection.roll = rezult.ToString();
                    MyConnection.login = log;
                    return true;
                }
                else
                {
                    MyConnection.roll = null;
                    return false;
                }
                   
            }
            catch
            {
                return false;
            }
        }
        static public bool GetFioUser(string log, string pass)
        {
            try
            {
                MyConnection.mycommand.CommandText = $@"Select fio from demo2.users where login ='{log}' and password='{pass}'";
                object rezult = MyConnection.mycommand.ExecuteScalar();
                if (rezult != null)
                {
                    MyConnection.fio = rezult.ToString();
                    MyConnection.login = log;
                    return true;
                }
                else
                {
                    return false;

                }
                  
            }
            catch
            {
                return false;
            }
        }
    }
}
