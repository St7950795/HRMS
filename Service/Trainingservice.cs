using HRMS_Main.Interface;
using HRMS_Main.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace HRMS_Main.Service
{
    public class Trainingservice : ITraining
    {
        SqlConnection conn;

        public Trainingservice()
        {

            string cnf = ConfigurationManager.ConnectionStrings["dbconn"].ConnectionString;
            conn = new SqlConnection(cnf);
            conn.Open();
        }


        public string addtrainer(HRMS_Main.Model.Trainers t)
        {
            String q = $"execute sp_AddTrainer '{t.fname}','{t.lname}','{t.email}','{t.description}','{t.status}','{t.phone}','{t.image}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }


        public List<HRMS_Main.Model.Trainers> fetchtrainer()
        {
            List<Model.Trainers> trainer = new List<Model.Trainers>();
            string q = "execute sp_FetchTrainer";
            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                int id = int.Parse(dr["Trainerid"].ToString());
                string fname = dr["FirstName"].ToString();
                string lname = dr["LastName"].ToString();

                string email = dr["Email"].ToString();
                string description = dr["description"].ToString();
                string status = dr["status"].ToString();
                string phone = dr["phone"].ToString();
                string image = dr["Profile"].ToString();





                var t = new HRMS_Main.Model.Trainers()
                {
                    trainerid = id,
                    fname = fname,
                    lname = lname,

                    email = email,
                    description = description,
                    status = status,
                    phone = phone,
                    image = image,




                };

                trainer.Add(t);
            }

            return trainer;
        }



        public string addtrainingtype(Trainingtype t)
        {
            string q = $"execute sp_AddTriningtype '{t.trainingtype}','{t.description}','{t.status}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }

        public List<Trainingtype> fetchtrainingtype()
        {
            List<Trainingtype> t1 = new List<Trainingtype>();
            string q = "execute fetchtrainingtype";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = int.Parse(rdr["Trainingtypeid"].ToString());
                string type = rdr["TrainingType"].ToString();
                string des = rdr["Description"].ToString();
                string status = rdr["status"].ToString();

                var e = new HRMS_Main.Model.Trainingtype()
                {
                    trainingtypeid = id,
                    trainingtype = type,
                    description = des,
                    status = status


                };

                t1.Add(e);

            }
            return t1;
        }

        public string addtraining(Training t)
        {
            string q = $"sp_addTraining '{t.trainerid}','{t.trainingtypeid}','{t.Roleid}','{t.trainingcost}','{t.description}','{t.status}','{t.startDate}','{t.EndDate}'";
            SqlCommand cmd = new SqlCommand(q, conn);
            string msg = cmd.ExecuteScalar().ToString();
            return msg;
        }

        public List<Role> fetchrole()
        {
            List<Role> role = new List<Role>();
            string q = "execute sp_fetchrole";
            SqlCommand cmd = new SqlCommand(q, conn);
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                int id = int.Parse(rdr["Roleid"].ToString());
                string name = rdr["Rolename"].ToString();
                string status = rdr["status"].ToString();

                var r = new Role()
                {
                    Rolename = name,
                    status = status
                };

                role.Add(r);
            }
            return role;
        }


        public List<training2> fetchtraining()
        {
            List<training2> training = new List<training2>();

            string q = "execute sp_fetchtraining";
            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            while (rdr.Read())
            {
                int tid = int.Parse(rdr["Trainingid"].ToString());
                string tname = rdr["FirstName"].ToString();
                string tyname = rdr["Trainingtype"].ToString();
                string rname = rdr["RoleName"].ToString();
                double trcost = double.Parse(rdr["Trainingcost"].ToString());
                string des = rdr["Description"].ToString();
                string status = rdr["Status"].ToString();
                string stdate = rdr["Startdate"].ToString();
                string eddate = rdr["Enddate"].ToString();

                var t1 = new training2()
                {
                    trainingid = tid,
                    fname = tname,
                    trainingtype = tyname,
                    Rolename = rname,
                    trainingcost = trcost,
                    description = des,
                    status = status,
                    startDate = stdate,
                    EndDate = eddate
                };

                training.Add(t1);
            }



            return training;
        }



     

        public string DeleteTraining(int id)
        {
            string q = "execute sp_deletetraining '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            int i = cmd.ExecuteNonQuery();

            return "Training deleted successfully";
        }






        public string DeleteTrainer(int id)
        {
            string q = "execute sp_deletetrainer '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            string msg = cmd.ExecuteScalar().ToString();
            return msg;


        }


        public string DeleteTrainingtype(int id)
        {
            string q = "execute sp_deletetrainingtype '" + id + "'";
            SqlCommand cmd = new SqlCommand(q, conn);

            return cmd.ExecuteScalar().ToString();
        }

        public HRMS_Main.Model.Trainers GetTrainerById(int id)
        {
            string q = "sp_GetTrainerById '" + id + "'";

            SqlCommand cmd = new SqlCommand(q, conn);

            SqlDataReader rdr = cmd.ExecuteReader();

            HRMS_Main.Model.Trainers t1 = null;

            if (rdr.Read())
            {
                t1 = new HRMS_Main.Model.Trainers()
                {
                    trainerid = Convert.ToInt32(rdr["Trainerid"]),
                    fname = rdr["FirstName"].ToString(),
                    lname = rdr["LastName"].ToString(),
                    phone = rdr["Phone"].ToString(),
                    email = rdr["Email"].ToString(),
                    description = rdr["Description"].ToString(),
                    status = rdr["Status"].ToString(),
                    image = rdr["Profile"].ToString()
                };
            }

            rdr.Close();
            conn.Close();

            return t1;
        }

     

       
    }

}
