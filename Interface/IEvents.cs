using HRMS_Main.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Main.Interface
{
    internal interface IEvents
    {
        string addeventtype(AddEventtype e );
      

        string AddEvent(AddEvent a);

        List<AddEvent> Getevent();



        List<AddEventtype> Geteventype();

        string DeleteEventType(int id);


         List<AddEvent>FetchEvents();



    }
}
