using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// =======================================================================================
/// Mengendalikan input pemain, fisika lompatan, pengelolaan skor, dan perilaku saat kalah.
/// Pasang pada GameObject pemain yang memiliki Rigidbody2D.
/// =======================================================================================

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;

    /// Variabel untuk mengatur saat pemain melompat. Atur di Inspector
    public float jumpForce;

    /// Referensi ke GameObject UI yang ditampilkan ketika pemain kalah. Atur di Inspector.
    public GameObject LoseScreenUI;

    private void Awake() {
        // Cache referensi Rigidbody2D pada Awake untuk kinerja.
        rb = GetComponent<Rigidbody2D>();
    }

    /// Skor saat ini untuk sesi permainan ini.
    public int score;

    /// Skor tertinggi yang tersimpan.
    public int hiScore;

    /// Referensi ke Text UI yang menampilkan skor saat ini. Atur di Inspector.
    public Text scoreUI;

    /// Referensi ke Text UI yang menampilkan skor tertinggi. Atur di Inspector.
    public Text hiScoreUI;

    // Kunci yang digunakan untuk menyimpan high score di PlayerPrefs.
    string HISCORE = "HISCORE";

    void Start()
    {
        // Load hiScore yang tersimpan (default 0 jika belum ada).
        hiScore = PlayerPrefs.GetInt(HISCORE);
    }

    void Update()
    {
        PlayerJump();
    }

    // Function Jump ketika mendeteksi input mouse/layar sentuh utama.
    void PlayerJump()
    {
        if (Input.GetMouseButtonDown(0)) {
            AudioManager.singleton.PlaySound(0);
            print("Jump");
            rb.velocity = Vector2.up * jumpForce;
        }
    }

    // Tangani logic saat pemain kalah: perbarui dan simpan hiScore bila perlu, tampilkan UI kalah, dan jeda permainan.
    void PlayerLose() {
        AudioManager.singleton.PlaySound(1);
        if (score > hiScore) {
            hiScore = score;
            PlayerPrefs.SetInt(HISCORE, hiScore);
        }
        hiScoreUI.text = "HighScore: " + hiScore.ToString();
        LoseScreenUI.SetActive(true);
        Time.timeScale = 0;
    }

    /// <summary>
    /// Memulai ulang scene saat ini dan mengembalikan Time.timeScale ke normal.
    /// Dipanggil oleh tombol UI Restart.
    /// </summary>
    public void RestartGame() {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Tambah skor dan perbarui tampilan UI skor.
    void AddScore() {
        AudioManager.singleton.PlaySound(2);
        score++;
        scoreUI.text = "Score: " + score.ToString();
    }

    // Deteksi tabrakan dengan obstacle; jika bertabrakan, panggil PlayerLose.
    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.collider.CompareTag("obstacle")) {
            PlayerLose();
        }
    }

    // Deteksi trigger yang digunakan untuk memberikan poin (mis. melewati celah).
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("score")) {
            AddScore();
        }
    }
}
