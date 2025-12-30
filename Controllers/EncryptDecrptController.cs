 using Ecomerce.Helper;
 using Microsoft.AspNetCore.Mvc;

namespace Ecomerce.Controllers
{
    
    
    [ApiController]
    [Route("api/[controller]")]
    public class EncryptDecrptController : ControllerBase
    {
        [HttpPost("encrypt")]
        public IActionResult EncryptData([FromBody] string Text)
        {
            var encryptedText = EncryptDecrypt.Encrypt(Text);
            return Ok(new { EncryptedText = encryptedText });
        }

        [HttpPost("decrypt")]
        public IActionResult DecryptData([FromBody] string Text)
        {
            var decryptedText = EncryptDecrypt.Decrypt(Text);
            return Ok(new { DecryptedText = decryptedText });
        }
    }
}