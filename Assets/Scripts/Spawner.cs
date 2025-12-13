using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject[] animalObjects; // Array of animal prefabs to spawn
    public int numberOfAnimalsToSpawn = 5; // Jumlah hewan yang ingin di-spawn
    public Vector3 animalSpawnAreaMin = new Vector3(-10, 5, -10); // Batas area spawn animal
    public Vector3 animalSpawnAreaMax = new Vector3(10, 5, 10);

    // Untuk Hunter
    public GameObject hunterObjects; // Prefab untuk hunter
    public int numberOfHuntersToSpawn = 3; // Jumlah hunter
    public Vector3 hunterSpawnAreaMin = new Vector3(-10, 0, -10); // Batas area hunter
    public Vector3 hunterSpawnAreaMax = new Vector3(10, 0, 10);

    public GameObject trapObjects;
    public int numberOfTrapsToSpawn = 5;
    public Vector3 trapSpawnAreaMin = new Vector3(-10, 5, -10); // Batas area spawn animal
    public Vector3 trapSpawnAreaMax = new Vector3(10, 5, 10);

    public LayerMask groundLayer;   // Layer Tanah
    public LayerMask obstacleLayer; // Layer Pohon/Batu/Objek Lain
    public float spawnCheckRadius = 1.0f;

    void Start()
    {
        SpawnAnimals();
        SpawnHunter();
        SpawnTraps();
    }
    void SpawnAnimals()
    {
        // Spawn sejumlah animal sesuai yang diinginkan
        for (int i = 0; i < numberOfAnimalsToSpawn; i++)
        {
            int index = Random.Range(0, animalObjects.Length); // Pilih prefab animal secara acak
            Vector3? validPos = GetValidSpawnPosition(animalSpawnAreaMin, animalSpawnAreaMax);

            if (validPos != null)
            {
                Quaternion randomRot = Quaternion.Euler(0, Random.Range(0, 360), 0);
                Instantiate(animalObjects[index], validPos.Value, randomRot);
            }
        }
    }

    void SpawnHunter()
    {
        for (int i = 0; i < numberOfHuntersToSpawn; i++)
        {
            // Cari posisi valid menggunakan area Hunter
            Vector3? validPos = GetValidSpawnPosition(hunterSpawnAreaMin, hunterSpawnAreaMax);

            if (validPos != null)
            {
                // Spawn Hunter (bisa ditambah rotasi random juga jika mau)
                Quaternion randomRot = Quaternion.Euler(0, Random.Range(0, 360), 0);
                Instantiate(hunterObjects, validPos.Value, randomRot);
            }
        }
    }

    void SpawnTraps()
    {
        for (int i = 0; i < numberOfTrapsToSpawn; i++)
        {
            // Panggil fungsi pintar dengan batas area khusus Trap
            Vector3? validPos = GetValidSpawnPosition(trapSpawnAreaMin, trapSpawnAreaMax);

            if (validPos != null)
            {
                Instantiate(trapObjects, validPos.Value, Quaternion.identity);
            }
        }
    }

    Vector3? GetValidSpawnPosition(Vector3 areaMin, Vector3 areaMax)
    {
        int maxAttempts = 10; // Coba 10 kali
        
        for (int i = 0; i < maxAttempts; i++)
        {
            // 1. Acak posisi X dan Z berdasarkan Min/Max yang Anda tentukan
            float randomX = Random.Range(areaMin.x, areaMax.x);
            float randomZ = Random.Range(areaMin.z, areaMax.z);
            
            // 2. Tembak sinar dari langit (Y = 100) tepat di koordinat X/Z tersebut
            Vector3 rayStart = new Vector3(randomX, 100f, randomZ);

            if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 200f, groundLayer))
            {
                // 3. Kita menemukan tanah!
                Vector3 spawnPoint = hit.point;

                // 4. Cek apakah tempat itu kosong (tidak kena pohon/batu)
                if (!Physics.CheckSphere(spawnPoint, spawnCheckRadius, obstacleLayer))
                {
                    // AMAN! Kembalikan posisi ini (sedikit di atas tanah)
                    return spawnPoint + Vector3.up * 0.1f; 
                }
            }
        }

        // Gagal menemukan tempat kosong
        return null; 
    }

    // Visualisasi Area di Editor agar mudah diatur
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        // Menggambar kotak batas Animal
        Vector3 centerAnimal = (animalSpawnAreaMin + animalSpawnAreaMax) / 2;
        Vector3 sizeAnimal = animalSpawnAreaMax - animalSpawnAreaMin;
        Gizmos.DrawWireCube(centerAnimal, sizeAnimal);

        Gizmos.color = Color.red;
        // Menggambar kotak batas Trap
        Vector3 centerTrap = (trapSpawnAreaMin + trapSpawnAreaMax) / 2;
        Vector3 sizeTrap = trapSpawnAreaMax - trapSpawnAreaMin;
        Gizmos.DrawWireCube(centerTrap, sizeTrap);
    }
}
