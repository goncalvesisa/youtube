using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace yt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly IWebHostEnvironment _hostingEnvironment;

        public VideoController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
        }

        /// <summary>
        /// Endpoint para streaming de vídeo (suporta 206 Partial Content).
        /// URL de teste: GET /api/video/stream/meuvideo.mp4
        /// </summary>
        [HttpGet("stream/{fileName}")]
        public IActionResult StreamVideo(string fileName)
        {
            // 1. Constrói o caminho completo para o arquivo.
            // Aqui, presumimos que seus vídeos estão na pasta 'Videos' na raiz do projeto.
            var filePath = Path.Combine(_hostingEnvironment.ContentRootPath, "Videos", fileName);

            // 2. Verifica se o arquivo existe.
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(); // Retorna 404 se o vídeo não for encontrado.
            }

            // 3. Define o tipo MIME do conteúdo (obrigatório para players).
            var mimeType = "video/mp4"; // Use o tipo MIME correto (ex: 'video/webm', 'video/quicktime')

            // 4. Retorna o arquivo físico.
            // O PhysicalFile é o método-chave:
            // - Ele lida com o FileStream.
            // - Ele verifica se há um cabeçalho 'Range' na requisição.
            // - Se houver 'Range', ele retorna 206 Partial Content.
            // - Se não houver, ele retorna 200 OK (o arquivo inteiro).
            return PhysicalFile(
                filePath,
                mimeType,
                enableRangeProcessing: true); // ESTE é o parâmetro que habilita o 206!
    }
    }
}