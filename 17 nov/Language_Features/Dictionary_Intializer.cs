using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Language_Features
{
    internal class Dictionary_Intializer
    {
        //Before
        public Dictionary_Intializer() 
        {
            var marks = new Dictionary<string, int>
            {
                {"math",90},
                {"Hindi",70 }
            };

            //After
            var mark = new Dictionary<string, int>
            {
                ["Math"]=90,
                ["Hindi"]=80
            };
        }

        

       
    }
}
