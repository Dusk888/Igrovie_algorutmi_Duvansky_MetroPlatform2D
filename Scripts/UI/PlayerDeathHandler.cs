using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerDeathHandler : MonoBehaviour{
    private IDamageable _damageable;
    private void Awake(){
        _damageable = GetComponent<IDamageable>();
    }
    private void OnEnable(){
        if (_damageable != null)
            _damageable.OnDied += RestartLevel;}
    private void OnDisable(){
        if (_damageable != null)
            _damageable.OnDied -= RestartLevel;
    }
    private void RestartLevel(){
        Debug.Log("Толян погиб");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }}