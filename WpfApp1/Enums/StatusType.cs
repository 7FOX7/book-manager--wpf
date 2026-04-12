using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Enums
{
    public enum StatusType
    {
        Finished = 1,

        [Display(Name = "Currently reading")]
        CurrentlyReading,

        [Display(Name = "Want to read")]
        WantToRead 
    }
}
