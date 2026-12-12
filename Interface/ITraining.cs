using HRMS_Main.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    internal interface ITraining
    {
        string addtrainer(HRMS_Main.Model.Trainers t);

        List<HRMS_Main.Model.Trainers> fetchtrainer();

        string addtrainingtype(Trainingtype t);

        List<Trainingtype> fetchtrainingtype();

        string addtraining(Training t);

        List<Role> fetchrole();

        List<training2> fetchtraining();
        string DeleteTraining(int id);

        HRMS_Main.Model.Trainers GetTrainerById(int id);

      

    }
}
