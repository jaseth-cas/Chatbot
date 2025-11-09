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

            try
            {
                enviando = true;
                BtnEnv.Enabled = false;
                LblEsta.Text = "Enviando…";

                TxtBox_Hist.AppendText($"Tú: {mensaje}\r\n");

                string respuesta = await openAI.EnviarMensajeAsync(mensaje);

                TxtBox_Hist.AppendText($"Asistente: {respuesta}\r\n\r\n");
                LblEsta.Text = "Listo";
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
            }
        }

        // Botón Limpiar
        private void BtnLimp_Click(object sender, EventArgs e)
        {
            TxtBox_Hist.Clear();
            Txtprompt.Clear();
            openAI.LimpiarHistorial();
            LblEsta.Text = "Historial borrado";
        }

        // Botón Copiar (opcional)
        private void BtnCop_Click(object sender, EventArgs e)
        {
            var historial = openAI.ObtenerHistorial();

            for (int i = historial.Count - 1; i >= 0; i--)
            {
                var mensaje = historial[i];

                // Verifica si el mensaje es del asistente
                if (mensaje is AssistantChatMessage)
                {
                    // Cada mensaje tiene un Content que puede tener múltiples partes (normalmente una sola)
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

    }
}


