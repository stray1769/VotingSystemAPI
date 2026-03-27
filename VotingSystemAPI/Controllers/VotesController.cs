using Microsoft.AspNetCore.Mvc;
using VotingAPI.Models;

namespace VotingAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VotesController : ControllerBase
    {
        private static long _nextID = 5;

        private static List<Vote> votes = new List<Vote>()
        {
            new Vote
            {
                Id = 1,
                VoterName = "Ivan Ivanov",
                Candidate = "Candidate A",
                PollingStation = 101,
                VoteTime = DateTime.Parse("01.03.2026 10:15")
            },
            new Vote
            {
                Id = 2,
                VoterName = "Anna Petrova",
                Candidate = "Candidate B",
                PollingStation = 101,
                VoteTime = DateTime.Parse("01.03.2026 11:20")
            },
            new Vote
            {
                Id = 3,
                VoterName = "Sergey Smirnov",
                Candidate = "Candidate A",
                PollingStation = 205,
                VoteTime = DateTime.Parse("01.03.2026 12:30")
            },
            new Vote
            {
                Id = 4,
                VoterName = "Olga Kuznetsova",
                Candidate = "Candidate C",
                PollingStation = 310,
                VoteTime = DateTime.Parse("01.03.2026 13:10")
            }
        };

        [HttpGet]
        public ActionResult<List<Vote>> GetAll()
        {
            if (votes.Count == 0)
            {
                return NoContent();
            }

            return Ok(votes);
        }

        [HttpGet("{id}")]
        public ActionResult<Vote> GetById(long id)
        {
            Vote? vote = votes.FirstOrDefault(v => v.Id == id);

            if (vote == null)
            {
                return NotFound(new { ErrorMessage = "Голос с таким ID не найден!" });
            }

            return Ok(vote);
        }

        [HttpPost]
        public ActionResult<Vote> Create([FromBody] Vote vote)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (votes.Any(v =>
                v.VoterName == vote.VoterName &&
                v.PollingStation == vote.PollingStation))
            {
                return Conflict(new
                {
                    ErrorMessage = "Этот избиратель уже голосовал на данном участке!"
                });
            }

            vote.Id = _nextID;
            _nextID++;

            votes.Add(vote);

            return CreatedAtAction(nameof(GetById), new { id = vote.Id }, vote);
        }

        [HttpPut("{id}")]
        public IActionResult Update(long id, [FromBody] Vote newVote)
        {

            Vote? oldVote = votes.FirstOrDefault(v => v.Id == id);

            if (oldVote == null)
            {
                return NotFound(new { ErrorMessage = "Голос не найден!" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            oldVote.VoterName = newVote.VoterName;
            oldVote.Candidate = newVote.Candidate;
            oldVote.PollingStation = newVote.PollingStation;
            oldVote.VoteTime = newVote.VoteTime;

            return Ok(oldVote);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(long id)
        {
            Vote? vote = votes.FirstOrDefault(v => v.Id == id);

            if (vote == null)
            {
                return NotFound(new { ErrorMessage = "Голос не найден!" });
            }

            votes.Remove(vote);

            return NoContent();
        }
    }
}