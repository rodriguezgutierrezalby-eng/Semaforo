using UnityEngine;

public class AudioEffecto : MonoBehaviour
{
 
    {
        private AudioSource : instancie;

    public static AudioEffecto Instance { get { return Instance; } }


        private void Awake()
        {
            if (Instance == null)
            {
                AudioEffecto.Instance = this;
            }
            if (GetComponent<AudioSource>();
            else
        {
            AudioSource = gameObject.AddComponent<AudioSource>();
        }
            else
            {
                Destroy(this);
            }
        }


    public void PlaySound()
    {

    }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
