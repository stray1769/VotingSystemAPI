using VotingAPI.Attributes;
using System.ComponentModel.DataAnnotations;

namespace VotingAPI.Models
{
    [VotingDateRange]
    public class Vote
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "Необходимо ввести имя избирателя!")]
        [RegularExpression(@"^[A-Za-zА-Яа-я\s]{2,50}$", ErrorMessage = "Имя содержит недопустимые символы")]
        public string VoterName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Необходимо ввести кандидата!")]
        [RegularExpression(@"^[A-Za-zА-Яа-я\s]{2,50}$", ErrorMessage = "Имя кандидата содержит недопустимые символы")]
        public string Candidate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Необходимо указать участок голосования!")]
        [Range(1, 9999, ErrorMessage = "Номер участка должен быть от 1 до 9999")]
        public int PollingStation { get; set; }

        [Required(ErrorMessage = "Необходимо указать дату голосования!")]
        public DateTime VoteTime { get; set; }
    }
}