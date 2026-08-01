using System;

namespace Terminal.Connect.Services
{
    // Aqui eu junto validacoes simples que uso em mais de um lugar.
    public static class Validation
    {
        // Confere se um texto tem cara de IP: 4 numeros separados por ponto, cada um de 0 a 255.
        public static bool IsValidIp(string ip)
        {
            if (ip == null)
                return false;

            string[] partes = ip.Split('.');
            if (partes.Length != 4)
                return false;

            foreach (string parte in partes)
            {
                int numero;
                if (!int.TryParse(parte, out numero))
                    return false;
                if (numero < 0 || numero > 255)
                    return false;
            }

            return true;
        }
    }
}
