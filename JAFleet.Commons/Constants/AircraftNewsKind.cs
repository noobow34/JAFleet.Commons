namespace JAFleet.Commons.Constants
{
    /// <summary>
    /// 機体ニュース（Aviation Wire の RSS を Gemini で判定）から作る更新候補の種類（aircraft_news_candidate.kind）。
    /// 特別塗装は aircraft.special_livery を、それ以外は aircraft.operation_code を変える。
    /// </summary>
    public static class AircraftNewsKind
    {
        /// <summary>特別塗装機が新しく登場した</summary>
        public const string LIVERY = "livery";

        /// <summary>新しい機体を受領した（引き渡し・日本への到着）。運用状況を「デリバリー」にする</summary>
        public const string DELIVERY = "delivery";

        /// <summary>受領した機体が営業運航を始めた（初就航）。運用状況を運用中（国際・国内・併用・貨物）にする</summary>
        public const string SERVICE_START = "service_start";

        /// <summary>退役した（ラストフライト・運航終了・売却）。運用状況を「退役（未抹消）」にする</summary>
        public const string RETIRE = "retire";

        public static readonly string[] ALL = [LIVERY, DELIVERY, SERVICE_START, RETIRE];

        public static string GetName(string? kind) => kind switch
        {
            LIVERY => "特別塗装",
            DELIVERY => "デリバリー",
            SERVICE_START => "運航開始",
            RETIRE => "退役",
            _ => kind ?? string.Empty,
        };

        /// <summary>日付欄の名前（候補の start_date が何の日か）</summary>
        public static string DateLabel(string? kind) => kind switch
        {
            DELIVERY => "受領日",
            RETIRE => "退役日",
            _ => "運航開始日",
        };

        /// <summary>運用状況を変える候補か（特別塗装以外）</summary>
        public static bool ChangesOperation(string? kind) => kind is DELIVERY or SERVICE_START or RETIRE;
    }
}
