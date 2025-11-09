using OpenAI.Chat;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatIA
{
    public partial class Chatbot : Form
    {
        private readonly OpenAIService openAI = new OpenAIService();
        private bool enviando = false;

        public Chatbot()
        {
            InitializeComponent();
            LblEsta.Text = "Listo"; // Estado inicial
            this.Load += Chatbot_Load; // Asigna el evento al cargar
        }

        // Evento del botón Enviar
        private async void BtnEnv_Click(object sender, EventArgs e)
        {
            await EnviarMensajeAsync();
        }

        // Enviar al presionar Enter (sin Shift)
        private async void Txtprompt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift && !enviando)
            {
                e.SuppressKeyPress = true;
                await EnviarMensajeAsync();
            }
        }

        // Enviar mensaje y mostrar respuesta
        private async Task EnviarMensajeAsync()
        {
            string mensaje = Txtprompt.Text.Trim();

            if (string.IsNullOrWhiteSpace(mensaje))
            {
                MessageBox.Show("Escribe un mensaje antes de enviar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 🔹 Validar longitud máxima
            if (mensaje.Length > 1000)
            {
                MessageBox.Show("El mensaje es demasiado largo (máx. 1000 caracteres).", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Normalizar saltos de línea
            mensaje = mensaje.Replace("\r\n", "\n");

            try
            {
                enviando = true;
                BtnEnv.Enabled = false;
                LblEsta.Text = "Enviando…";
                Cursor = Cursors.WaitCursor;

                TxtBox_Hist.AppendText($"Tú: {mensaje}\r\n");

                string respuesta = await openAI.EnviarMensajeAsync(mensaje);

                TxtBox_Hist.AppendText($"Asistente: {respuesta}\r\n\r\n");
                LblEsta.Text = "Listo";
                await Task.Delay(1000);
            }
            catch (Exception ex)
            {
                LblEsta.Text = $"Error: {ex.Message}";
            }
            finally
            {
                enviando = false;
                BtnEnv.Enabled = true;
                Txtprompt.Clear();
                Cursor = Cursors.Default;
            }
        }

        // Botón Limpiar (reinicia todo el chat)
        private async void BtnLimp_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpia el historial interno y los campos
                TxtBox_Hist.Clear();
                Txtprompt.Clear();
                openAI.LimpiarHistorial();

                // Mensaje de bienvenida (como al iniciar)
                TxtBox_Hist.AppendText("🤖 Bienvenido al Chat IA\n");
                TxtBox_Hist.AppendText("Conectando al servidor de OpenAI...\n\n");
                LblEsta.Text = "Conectando...";

                // Realiza una prueba rápida de conexión
                string respuesta = await openAI.EnviarMensajeAsync("Hola, ¿estás ahí?");
                TxtBox_Hist.AppendText($"Asistente: {respuesta}\r\n\r\n");

                LblEsta.Text = "Listo ✅";
            }
            catch (Exception ex)
            {
                TxtBox_Hist.AppendText("❌ No se pudo reconectar al asistente.\r\n");
                LblEsta.Text = $"Error: {ex.Message}";
            }
        }


        // Botón Copiar (opcional)
        private void BtnCop_Click(object sender, EventArgs e)
        {
            var historial = openAI.ObtenerHistorial();

            for (int i = historial.Count - 1; i >= 0; i--)
            {
                var mensaje = historial[i];
                if (mensaje is AssistantChatMessage)
                {
                    string texto = mensaje.Content?[0]?.Text ?? "";
                    if (!string.IsNullOrEmpty(texto))
                    {
                        Clipboard.SetText(texto);
                        LblEsta.Text = "Respuesta copiada ✅";
                        return;
                    }
                }
            }
            LblEsta.Text = "Nada que copiar.";
        }

        // 🟢 Prueba automática y bienvenida al cargar el formulario
        private async void Chatbot_Load(object sender, EventArgs e)
        {
            try
            {
                LblEsta.Text = "Conectando con el asistente...";
                TxtBox_Hist.AppendText("🤖 Bienvenido al Chat IA\n");
                TxtBox_Hist.AppendText("Conectando al servidor de OpenAI...\n\n");

                var respuesta = await openAI.EnviarMensajeAsync("Hola, ¿estás ahí?");
                TxtBox_Hist.AppendText($"Asistente: {respuesta}\r\n\r\n");
                LblEsta.Text = "Listo ✅";
            }
            catch (Exception ex)
            {
                LblEsta.Text = $"Error en prueba: {ex.Message}";
                TxtBox_Hist.AppendText("❌ No se pudo conectar al asistente.\r\n");
            } 
        }

        private void TxtBox_Hist_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



