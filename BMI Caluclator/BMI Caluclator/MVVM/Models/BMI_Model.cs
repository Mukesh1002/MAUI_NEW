using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BMI_Caluclator.MVVM.Models
{
    [AddINotifyPropertyChangedInterface]
    public class BMI_Model
    {
        private float result;

        public float Height { get; set; }

        public float Weight { get; set; }

        public float Result
        {
            get {

                return ((Weight/Height)/Height)*10000; 
            }
            set
            {
                result = value;
            }

           
        }
    }
}

/*public float Result
{
    get
    {
        return ((Weight / Height) / Height) * 10000;
    }
}*/
