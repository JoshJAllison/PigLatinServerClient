// See https://aka.ms/new-console-template for more information

using System;
using System.Net.Sockets;
using System.Text;

// 1. Initialize and Connect
TcpClient tcpClient = new TcpClient();
Console.WriteLine("Connecting to server...");

try
{
    // Ensure the Server is running before this step!
    tcpClient.Connect("127.0.0.1", 5000);
    Console.WriteLine("Connected!");

    NetworkStream nStream = tcpClient.GetStream();

    Console.WriteLine("Enter a message to be translated...");
    string? message = Console.ReadLine();

    if (!string.IsNullOrEmpty(message))
    {
        // 2. Send Request
        byte[] request = Serialize(message);
        nStream.Write(request, 0, request.Length);

        Console.WriteLine($"Sent: \"{message}\"");

        // TODO: Read response from stream and display to user
        // 3. Receive Response (Block until data arrives)
        // We read the first byte to know how long the incoming message is
        int byteCount = nStream.ReadByte();

        if (byteCount > -1)
        {
            byte[] responseBuffer = new byte[byteCount];
            // Read the exact amount of bytes expected
            nStream.Read(responseBuffer, 0, responseBuffer.Length);

            string translatedMessage = Encoding.ASCII.GetString(responseBuffer);
            Console.WriteLine($"Received: \"{translatedMessage}\"");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

static byte[] Serialize(string request)
{
    byte[] responseBytes = Encoding.ASCII.GetBytes(request);
    byte responseLength = (byte)responseBytes.Length;

    // Allocate 1 byte for header + N bytes for data
    byte[] rawData = new byte[responseLength + 1];

    // Set the first byte to the length
    rawData[0] = responseLength;

    // Copy the string data into the array starting at index 1
    responseBytes.CopyTo(rawData, 1);

    return rawData;
}
