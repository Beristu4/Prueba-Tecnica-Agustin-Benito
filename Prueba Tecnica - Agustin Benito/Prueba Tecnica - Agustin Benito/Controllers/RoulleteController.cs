using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Prueba_Tecnica___Agustin_Benito.Context;
using Prueba_Tecnica___Agustin_Benito.Dtos;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;

namespace Prueba_Tecnica___Agustin_Benito.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class RoulleteController : ControllerBase
    {
        private readonly MyDbContext context;
        private readonly Random _random = new Random();
        public RoulleteController(MyDbContext db)
        {
            context = db;
        }

        //Punto 1
        [HttpGet("spin")]
        public ActionResult<RoulleteResultDto> RoulleteResult()
        {

            int numberRoullete = _random.Next(0, 37);
            string colorRoullete = _random.Next(0, 2) == 0 ? "Red" : "Black";

            Dtos.RoulleteResultDto result = new Dtos.RoulleteResultDto
            {
                Color = colorRoullete,
                Number = numberRoullete,
                EvenOdd = numberRoullete % 2 == 0 ? "Even" : "Odd"
            };

            return result;
        }

        //Punto 2 y 3
        [HttpPost("save-user")]
        public async Task<ActionResult> SaveUser([FromQuery] string userName , [FromQuery] decimal amount)
        {
            if (string.IsNullOrWhiteSpace(userName)) return BadRequest("El usuario es requerido para la creacion");

            string userCaseSensitive = userName.Trim().ToLower();

            var user = await context.Users.FirstOrDefaultAsync(x => x.UserNameSensitive == userCaseSensitive);
            
            //Punto 2 la creacion del usuario 
            if(user == null)
            {
                user = new Models.Users
                {
                    UserName = userName.Trim(),
                    UserNameSensitive = userCaseSensitive,
                    Amount = amount,
                    CreateDate = DateTime.Now,
                    UpdateDate = null,
                };

                context.Users.Add(user);
            }
            else //Punto 3 verificamos si el usuario existe y modificamos solo el monto
            {
                user.Amount = amount;
                context.Users.Update(user);
            }

            await context.SaveChangesAsync();
            return Ok(new {user.UserName, user.Amount});
        }


        [HttpPost("save-user-result")]
        public ActionResult<UserResultDto> UserRoulleteResult([FromBody] BetUserDto userBet)
        {

            if (userBet.Amount < 0) return BadRequest("La cantidad ingresada debe ser mayor a 0");
            if (userBet.UserName.IsNullOrEmpty()) return BadRequest("El usuario no puede estar vacio");

            int numberRoullete = _random.Next(0, 37);
            string colorRoullete = _random.Next(0, 2) == 0 ? "Red" : "Black";

            decimal wonAmount = -userBet.Amount;
            string message = "Has perdido lo siento!";

            if (userBet.BetType.Equals("Color"))
            {
                if (string.IsNullOrEmpty(userBet.Color)) return BadRequest("El tipo de apuesta es requerido");// por las dudas desde el front no deberia llegar vacio

                if(userBet.Color == colorRoullete)
                {
                    wonAmount = Math.Round(userBet.Amount * 0.5m, 2);
                    message = "Acertaste al color has ganado felicitaciones!";
                }
            }
            else if (userBet.BetType == "EvenOdd")
            {
                if (string.IsNullOrEmpty(userBet.Color)) return BadRequest("El tipo de apuesta es requerido");// por las dudas desde el front no deberia llegar vacio

                //PAR
                if (numberRoullete % 2 == 0 && userBet.EvenOrOdd.Equals("Even"))
                {
                    wonAmount = Math.Round(userBet.Amount * 1.0m, 2);
                    message = "Acertaste al Par/Impar has ganado felicitaciones!";
                }

                if (numberRoullete % 2 != 0 && userBet.EvenOrOdd.Equals("Odd"))
                {
                    wonAmount = Math.Round(userBet.Amount * 1.0m, 2);
                    message = "Acertaste al Par/Impar has ganado felicitaciones!";
                }
               
            }
            else if (userBet.BetType == "NumberColor")
            {

                if (userBet.Number == numberRoullete && userBet.Color == colorRoullete)
                {
                    wonAmount = Math.Round(userBet.Amount * 3.0m, 2);
                    message = "Acertaste al color y al numero has ganado felicitaciones!";
                }
            }
            else
            {
                return BadRequest("Hubo un error en el tipo de apuesta");
            }

            return Ok(new UserResultDto
            {
                Number = numberRoullete,
                Color = colorRoullete,
                PrizeNet = wonAmount,
                Message = message
            });
        }
    }
}
