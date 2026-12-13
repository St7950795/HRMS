using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using HRMS_Main.Interface;
using HRMS_Main.Model;
using static HRMS_Main.Services.FmData;

namespace HRMS_Main.Service
{
    public class Trainingservice : ITraining
    {
        public string addtrainer(Model.Trainers trainer) =>
            Convert.ToString(Scalar("sp_AddTrainer", TrainerValues(trainer)));

        public void UpdateTrainer(Model.Trainers trainer) =>
            Execute("UpdateTrainer", new[] { Value("TrainerId", trainer.trainerid) }.Concat(TrainerValues(trainer)).ToArray());

        public List<Model.Trainers> fetchtrainer() => Read("sp_FetchTrainer", ReadTrainer);

        public string addtrainingtype(Trainingtype type) =>
            Convert.ToString(Scalar("sp_AddTriningtype", Value("TrainingType", type.trainingtype),
                Value("Description", type.description), Value("status", type.status)));

        public List<Trainingtype> fetchtrainingtype() =>
            Read("fetchtrainingtype", row => new Trainingtype
            {
                trainingtypeid = (int)row["Trainingtypeid"],
                trainingtype = Convert.ToString(row["TrainingType"]),
                description = Convert.ToString(row["Description"]),
                status = Convert.ToString(row["status"])
            });

        public string addtraining(Training training)
        {
            Execute("sp_addTraining", TrainingValues(training));
            return "Training added.";
        }

        public void UpdateTraining(Training training) =>
            Execute("UpdateTraining", new[] { Value("Trainingid", training.trainingid) }.Concat(TrainingValues(training)).ToArray());

        public Training GetTraining(int id) => Read("GetTraining", row => new Training
        {
            trainingid = (int)row["Trainingid"],
            trainerid = (int)row["TrainerId"],
            trainingtypeid = (int)row["Trainingtypeid"],
            Roleid = (int)row["Roleid"],
            trainingcost = Convert.ToDouble(row["Trainingcost"]),
            description = Convert.ToString(row["Description"]),
            status = Convert.ToString(row["status"]),
            startDate = Convert.ToString(row["startdate"]),
            EndDate = Convert.ToString(row["enddate"])
        }, Value("Trainingid", id)).SingleOrDefault();

        public List<Role> fetchrole() => Read("sp_fetchrole", row => new Role
        {
            Roleid = (int)row["Roleid"],
            Rolename = Convert.ToString(row["Rolename"])
        });

        public List<training2> fetchtraining() => Read("sp_fetchtraining", row => new training2
        {
            trainingid = (int)row["Trainingid"],
            fname = Convert.ToString(row["FirstName"]),
            trainingtype = Convert.ToString(row["Trainingtype"]),
            Rolename = Convert.ToString(row["RoleName"]),
            trainingcost = Convert.ToDouble(row["Trainingcost"]),
            description = Convert.ToString(row["Description"]),
            status = Convert.ToString(row["Status"]),
            startDate = Convert.ToString(row["Startdate"]),
            EndDate = Convert.ToString(row["Enddate"])
        });

        public string DeleteTraining(int id)
        {
            Execute("sp_deletetraining", Value("Trainingid", id));
            return "Training deleted.";
        }

        public string DeleteTrainer(int id) => Convert.ToString(Scalar("sp_deletetrainer", Value("TrainerId", id)));

        public string DeleteTrainingtype(int id) =>
            Convert.ToString(Scalar("sp_deletetrainingtype", Value("Trainingtypeid", id)));

        public Model.Trainers GetTrainerById(int id) =>
            Read("GetTrainer", ReadTrainer, Value("TrainerId", id)).SingleOrDefault();

        private static Model.Trainers ReadTrainer(SqlDataReader row) => new Model.Trainers
        {
            trainerid = (int)row["Trainerid"],
            fname = Convert.ToString(row["FirstName"]),
            lname = Convert.ToString(row["LastName"]),
            phone = Convert.ToString(row["Phone"]),
            email = Convert.ToString(row["Email"]),
            description = Convert.ToString(row["Description"]),
            status = Convert.ToString(row["Status"]),
            image = Convert.ToString(row["Profile"])
        };

        private static SqlParameter[] TrainerValues(Model.Trainers item) => new[]
        {
            Value("FirstName", item.fname), Value("LastName", item.lname), Value("Email", item.email),
            Value("Description", item.description), Value("Status", item.status), Value("Phone", item.phone),
            Value("Profile", item.image ?? string.Empty)
        };

        private static SqlParameter[] TrainingValues(Training item) => new[]
        {
            Value("TrainerId", item.trainerid), Value("Trainingtypeid", item.trainingtypeid), Value("Roleid", item.Roleid),
            Value("Trainingcost", Convert.ToDecimal(item.trainingcost)), Value("Description", item.description),
            Value("status", item.status), Value("startdate", item.startDate), Value("enddate", item.EndDate)
        };
    }
}
