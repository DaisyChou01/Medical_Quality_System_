namespace MyProject.Models
{
    public class MultiDashboardViewModel
    {
        public string SelectedStart { get; set; } = "";
        public string SelectedEnd { get; set; } = "";
        public string SelectedDept { get; set; } = "全部";

        public int RangeTotal { get; set; }
        public int RangeFirst { get; set; }
        public double RangeFirstRate { get; set; }

        public int RangeInVisits { get; set; }
        public int RangeBedDays { get; set; }
        public double RangeAlos { get; set; }
        public double RangeOccRate { get; set; }

        public int RangeERVisits { get; set; }
        public int RangeBordings { get; set; }
        public double RangeAdmissionRate { get; set; }

        public List<OpdTrendItem> OpdTrend { get; set; } = new();

        public List<InptTrendItem> InptTrend { get; set; } = new();
        public List<ERTrendItem> ERTrend { get; set; } = new();

    }

    //門診趨勢明細類別
    public class OpdTrendItem
    {
        public string YM { get; set; } = "";
        public int TotalVisits { get; set; }
        public int FirstVisits { get; set; }
        public double FirstVisitRate { get; set; }
    }

    //住院趨勢明細類別
    public class InptTrendItem
    {
        public string YM { get; set; } = "";
        public int TotalInVisits { get; set; }
        public int TotalBeddays { get; set; }
        public double ALOS { get; set; }
        public double OccRate { get; set; }
    }

    //急診趨勢明細類別
    public class ERTrendItem
    {
        public string YM { get; set; } = "";
        public int TotalERVisits { get; set; }
        public int TotalBordings { get; set; }
        public double AdmissionRate { get; set; }
    }
}


