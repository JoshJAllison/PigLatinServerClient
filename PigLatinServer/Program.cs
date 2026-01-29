// See https://aka.ms/new-console-template for more information

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

TcpListener tcpListener = new TcpListener(IPAddress.Parse("127.0.0.1"), 5000);
tcpListener.Start();
Console.WriteLine("Server started on 127.0.0.1:5000. Waiting for connection...");

TcpClient tcpClient = tcpListener.AcceptTcpClient();
Console.WriteLine("Client connected!");

NetworkStream nStream = tcpClient.GetStream();

string message = ReadFromStream(nStream);
Console.WriteLine("Received: \"" + message + "\"");

string translatedMessage = Translate(message);
Console.WriteLine("Sending: \"" + translatedMessage + "\"");

// TODO: Serialize the translated message and write it to the stream
// 1. Convert string to bytes
byte[] responseBytes = Encoding.ASCII.GetBytes(translatedMessage);
// 2. Send the length prefix (as per the protocol in ReadFromStream)
nStream.WriteByte((byte)responseBytes.Length);
// 3. Send the actual data
nStream.Write(responseBytes, 0, responseBytes.Length);

Console.WriteLine("Message sent. Press any key to exit.");
Console.ReadKey();

static string Translate(string message)
{
    // Basic Pig Latin Logic
    string[] words = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string[] translatedWords = new string[words.Length];
    string vowels = "AEIOUaeiou";

    for (int i = 0; i < words.Length; i++)
    {
        string word = words[i];
        if (string.IsNullOrEmpty(word)) continue;

        // If starts with vowel, add "way"
        if (vowels.IndexOf(word[0]) >= 0)
        {
            translatedWords[i] = word + "way";
        }
        else
        {
            // Find index of first vowel
            int firstVowelIndex = -1;
            for (int j = 0; j < word.Length; j++)
            {
                if (vowels.IndexOf(word[j]) >= 0)
                {
                    firstVowelIndex = j;
                    break;
                }
            }

            if (firstVowelIndex > 0)
            {
                // Move consonants to end and add "ay"
                string prefix = word.Substring(0, firstVowelIndex);
                string suffix = word.Substring(firstVowelIndex);
                translatedWords[i] = suffix + prefix + "ay";
            }
            else
            {
                // No vowels found (e.g. "my"), just add "ay"
                translatedWords[i] = word + "ay";
            }
        }
    }

    return string.Join(" ", translatedWords);
}

static string ReadFromStream(NetworkStream stream)
{
    int messageLength = stream.ReadByte();
    // Check if the stream is closed/empty
    if (messageLength == -1) return "";

    byte[] messageBytes = new byte[messageLength];
    stream.Read(messageBytes, 0, messageLength);
    return Encoding.ASCII.GetString(messageBytes);
}