using BMI_Caluclator.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMI_Caluclator.MVVM.ViewsModel
{
    public class BMI_ViewsModel
    {

        public BMI_Model BMI {  get; set; }

        public BMI_ViewsModel() 
        {
            BMI = new BMI_Model();
            BMI.Height = 180;
            BMI.Weight = 70;
        }

    }
}
