
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SSCafe.UserManagement.Application.DTOs;
using SSCafe.UserManagement.Infrastructure.DynamoDB;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SSCafe.UserManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IAmazonDynamoDB _dynamoDB;

        public AuthController(
            IConfiguration config,
            DynamoDBContext context)
        {
            _config = config;
            _dynamoDB = context.Client;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDTO)
        {
            // Find user by email and password
            var userResponse = await _dynamoDB.ScanAsync(new ScanRequest
            {
                TableName = "SSCafe-Users",
                FilterExpression = "Email = :email AND Password = :password",
                ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                {
                    [":email"] = new AttributeValue { S = loginDTO.Email },
                    [":password"] = new AttributeValue { S = loginDTO.Password }
                }
            });

            var userItem = userResponse.Items.FirstOrDefault();

            if (userItem == null)
            {
                return Ok("User is not valid");
            }

            var userId = int.Parse(
                userItem["Id"].N,
                CultureInfo.InvariantCulture
            );

            var userEmail = userItem["Email"].S;
            var userName = userItem["Name"].S;

            var role = " ";

            // Get user role using UserId partition key
            var userRoleResponse = await _dynamoDB.QueryAsync(
                new QueryRequest
                {
                    TableName = "SSCafe-UserRoles",
                    KeyConditionExpression = "UserId = :userId",
                    ExpressionAttributeValues =
                        new Dictionary<string, AttributeValue>
                        {
                            [":userId"] = new AttributeValue
                            {
                                N = userId.ToString(CultureInfo.InvariantCulture)
                            }
                        }
                });

            var userRoleItem = userRoleResponse.Items.FirstOrDefault();

            if (userRoleItem != null)
            {
                var roleId = userRoleItem["RoleId"].N;

                // Get role using its Id
                var roleResponse = await _dynamoDB.GetItemAsync(
                    new GetItemRequest
                    {
                        TableName = "SSCafe-Roles",
                        Key = new Dictionary<string, AttributeValue>
                        {
                            ["Id"] = new AttributeValue { N = roleId }
                        }
                    });

                if (roleResponse.Item != null &&
                    roleResponse.Item.TryGetValue("Name", out var roleName))
                {
                    role = roleName.S;
                }
            }

            // Generate JWT token
            var tokenHandler = new JwtSecurityTokenHandler();

            var jwtSecret = _config["Jwt:Secret"];

            if (string.IsNullOrWhiteSpace(jwtSecret))
            {
                throw new InvalidOperationException(
                    "JWT secret is missing from configuration."
                );
            }

            var key = Encoding.ASCII.GetBytes(jwtSecret);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Email, userEmail)
                }),

                Expires = DateTime.UtcNow.AddHours(2),

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new
            {
                Token = tokenHandler.WriteToken(token),
                Role = role,
                UserName = userName
            });
        }
    }
}
