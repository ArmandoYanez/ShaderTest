using UnityEngine;

public class AnimationFrameCutter : MonoBehaviour
{
    public Animator animator;
    [Range(1, 60)] public int targetFPS = 12; // 12 fps = estilo Spider-Verse

    private float timer;
    private float frameTime;

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        frameTime = 1f / targetFPS;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= frameTime)
        {
            animator.Update(timer); // avanza la animación cada cierto tiempo
            timer = 0f;
        }
    }
}
