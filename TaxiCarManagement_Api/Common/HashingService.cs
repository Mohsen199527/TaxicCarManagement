using System.Security.Cryptography;

namespace TaxiCarManagement_Api.Services;

public static class HashingService
{
    public static byte[] Hashing(byte[] bytes)
        => SHA256.HashData(bytes);
    
}