using mvc.net_b.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace mvc.net_b.Controllers.db_contest
{
    public class student_db
    {
        public void insert(Models.student s)
        {
            SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=\"C:\\prinsal\\mvc.net b\\App_Data\\Database1.mdf\";Integrated Security=True");
            SqlCommand cmd = new SqlCommand("insert into student values (@sname,@scity)", con);

            cmd.Parameters.AddWithValue("@sname", s.studentName);
            cmd.Parameters.AddWithValue("@scity", s.studentcity);

            con.Open();

            cmd.ExecuteNonQuery();
            con.Close();

        }

        internal void Student_db(student s)
        {
            throw new NotImplementedException();
        }

        internal void UPDATESTUDENT(student s1)
        {
            throw new NotImplementedException();
        }
    }
}