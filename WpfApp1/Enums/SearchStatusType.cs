using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WpfApp1.Enums
{
    public enum SearchStatusType
    {
        [Display(Name="Loading...")]
        Loading,
        Error,

        [Display(Name="No results")]
        NoResults
    }
}
