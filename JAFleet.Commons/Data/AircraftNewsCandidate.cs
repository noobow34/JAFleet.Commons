using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JAFleet.Commons.Data
{
    /// <summary>
    /// 機体ニュースから作った機体更新の候補。記事1本につき機体の数だけ行ができる。
    /// 承認するとaircraft.special_liveryへ反映し、却下すると何も変えずに処理済みにする。
    /// </summary>
    [Table("aircraft_news_candidate")]
    public partial class AircraftNewsCandidate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("candidate_id")]
        public int CandidateId { get; set; }

        [Column("news_id")]
        public int NewsId { get; set; }

        /// <summary>記事から読んだレジ。書かれていなければnull（人が入れる）</summary>
        [Column("registration_number")]
        public string? RegistrationNumber { get; set; }

        /// <summary>何の候補か（<see cref="Constants.AircraftNewsKind"/>）。特別塗装・デリバリー・運航開始・退役</summary>
        [Column("kind")]
        public string Kind { get; set; } = Constants.AircraftNewsKind.LIVERY;

        /// <summary>
        /// 特別塗装以外の候補で、変える先の運用状況（operation_code）。
        /// 未処理なら記事から決めた値（決められなければ null。人が選ぶ）、承認したら実際に入れた値
        /// </summary>
        [Column("operation_code")]
        public string? OperationCode { get; set; }

        /// <summary>候補を作った時点の aircraft.operation_code</summary>
        [Column("current_operation_code")]
        public string? CurrentOperationCode { get; set; }

        /// <summary>記事から読んだ塗装名</summary>
        [Column("livery_name")]
        public string? LiveryName { get; set; }

        /// <summary>候補を作った時点のaircraft.special_livery。あとで変わっても経緯が追える</summary>
        [Column("current_livery")]
        public string? CurrentLivery { get; set; }

        /// <summary><see cref="Constants.AircraftNewsStatus"/></summary>
        [Column("status")]
        public string Status { get; set; } = Constants.AircraftNewsStatus.PENDING;

        /// <summary>承認して実際にaircraftへ入れた値。画面で書き換えられるのでlivery_nameとは別に持つ</summary>
        [Column("applied_livery")]
        public string? AppliedLivery { get; set; }

        /// <summary>
        /// 記事から読んだ特別塗装機の運航開始日。書かれていなければnull（画面で入れられる）。
        /// 承認した時点で未来の日付なら、すぐには反映せずaircraft_reservationへ予約する。
        /// </summary>
        [Column("start_date")]
        public DateTime? StartDate { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        /// <summary>承認・却下した日時</summary>
        [Column("resolved_at")]
        public DateTime? ResolvedAt { get; set; }
    }
}
