using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Net.Http; // 🔹 Mejora: para capturar errores de red
using System.Threading.Tasks;

namespace ChatIA
{
    /// <summary>
    /// Servicio central que maneja la conexión y comunicación con OpenAI GPT.
    /// </summary>
    public class OpenAIService
    {
        private readonly ChatClient _chatClient;
        private readonly List<ChatMessage> _historial = new();

        public OpenAIService()
        {
            // Leer la API key desde variable de entorno
            var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
                throw new Exception("No se encontró la variable de entorno OPENAI_API_KEY. Establécela antes de continuar.");

            // Crear cliente con el modelo más eficiente
            _chatClient = new ChatClient(
                model: "gpt-4o-mini",
                apiKey: apiKey
            );
        }

        /// <summary>
        /// Envía un mensaje del usuario y obtiene la respuesta del modelo, manteniendo el contexto del chat.
        /// </summary>
        public async Task<string> EnviarMensajeAsync(string mensajeUsuario)
        {
            try
            {
                // Agregar mensaje del usuario al historial
                _historial.Add(ChatMessage.CreateUserMessage(mensajeUsuario));

                // Limitar el tamaño del historial (mantener memoria corta)
                if (_historial.Count > 10)
                    _historial.RemoveAt(0);

                // Enviar conversación completa al modelo
                var response = await _chatClient.CompleteChatAsync(_historial);

                var textoRespuesta = response.Value.Content[0].Text.Trim();

                // Agregar respuesta al historial
                _historial.Add(ChatMessage.CreateAssistantMessage(textoRespuesta));

                return textoRespuesta;
            }
            // 🔹 Mejora: Manejo de errores específicos
            catch (HttpRequestException)
            {
                return "No se pudo conectar. Intenta de nuevo.";
            }
            catch (TaskCanceledException)
            {
                return "Tiempo de espera agotado. Reintenta.";
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("401"))
                    return "API key inválida o ausente.";
                else if (ex.Message.Contains("429"))
                    return "Límite alcanzado, espera unos segundos.";
                else if (ex.Message.Contains("5"))
                    return "Servicio ocupado. Reintenta más tarde.";
                else
                    return $"Error al conectar con OpenAI: {ex.Message}";
            }
        }

        /// <summary>
        /// Limpia el historial de conversación.
        /// </summary>
        public void LimpiarHistorial()
        {
            _historial.Clear();
        }

        /// <summary>
        /// Devuelve el historial completo de conversación (opcional).
        /// </summary>
        public List<ChatMessage> ObtenerHistorial() => _historial;
    }
}


