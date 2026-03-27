using VotingAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace VotingAPI.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class VotingDateRangeAttribute : ValidationAttribute
    {
        public VotingDateRangeAttribute()
        {
            ErrorMessage = "Дата голосования не может быть в будущем!";
        }

        public override bool IsValid(object? value)
        {
            if (value is not Vote vote)
            {
                return false;
            }

            return vote.VoteTime <= DateTime.Now;
        }
    }
}