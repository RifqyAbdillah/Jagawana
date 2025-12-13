
public interface ICatchable 
{
    // Setiap objek yang bisa ditangkap WAJIB punya fungsi ini
    void BeCaught();

    // Setiap objek WAJIB punya status ini (untuk cek sudah ditangkap/belum)
    bool IsAlreadyCaught { get; }
}