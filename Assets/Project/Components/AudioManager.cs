using UnityEngine;

public class AudioManager : MonoBehaviour
{
  public static AudioManager Instance { get; private set; }

  [SerializeField] private AudioSource sfxSource;

  [SerializeField] private AudioClip buildSound;
  [SerializeField] private AudioClip upgradeSound;
  [SerializeField] private AudioClip awakenSound;
  [SerializeField] private AudioClip healSound;
  [SerializeField] private AudioClip waveSound;
  [SerializeField] private AudioClip clickSound;
  [SerializeField] private AudioClip towerShootSound;
  [SerializeField] private AudioClip enemyShootSound;
  [SerializeField] private AudioClip openPanelSound;


  private void Awake()
  {
    Instance = this;
  }

  public void PlayBuild(float volume) => PlaySound(buildSound, volume);
  public void PlayUpgrade(float volume) => PlaySound(upgradeSound, volume);
  public void PlayAwaken(float volume) => PlaySound(awakenSound, volume);
  public void PlayHeal(float volume) => PlaySound(healSound, volume);
  public void PlayWave(float volume) => PlaySound(waveSound, volume);
  public void PlayOpenPanel(float volume) => PlaySound(openPanelSound, volume);
  public void PlayClick(float volume) => PlaySound(clickSound, volume);
  public void PlayTowerShoot(float volume) => PlaySound(towerShootSound, volume);
  public void PlayEnemyAttack(float volume) => PlaySound(enemyShootSound, volume);

  private void PlaySound(AudioClip clip, float volume)
  {
    if (clip == null) return;
    sfxSource.volume = volume;
    sfxSource.PlayOneShot(clip);

  }
}