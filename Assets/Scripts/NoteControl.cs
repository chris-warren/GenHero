using UnityEngine;

public class NoteControl : MonoBehaviour
{
    public Note note;
    public NoteSpawner spawner;
    public float despawnDelay;
    public bool greyedOut;
    

    // Start is called before the first frame update
    void Start()
    {
        despawnDelay = 0.5f;
    }

    // Update is called once per frame
    void Update()
    {
        double songTime = spawner.audioPlayer.GetSongTime();
        double timeUntilHit = note.time - songTime;

        float x = -(float)timeUntilHit * spawner.scrollSpeed;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);

        if (timeUntilHit < -despawnDelay)
        {
            Destroy(gameObject);
        }

        if (note.judged && note.wasHit)
        {
            Destroy(gameObject);
        }
        if (note.judged && !note.wasHit && !greyedOut)
        {
            GetComponent<Renderer>().material.color = Color.grey;
            greyedOut = true;
        }
    }
}
