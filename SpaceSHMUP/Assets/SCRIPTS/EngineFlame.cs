using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
[DefaultExecutionOrder(100)]
public class EngineFlame : MonoBehaviour
{
    private ParticleSystem flames;
    private Transform ship;
    private Vector3 previousPosition;

    private void Awake()
    {
        flames = GetComponent<ParticleSystem>();

        Hero hero = GetComponentInParent<Hero>();

        if (hero == null)
        {
            Debug.LogError(
                "EngineFlame, Hero nesnesinin altında olmalı.",
                this
            );

            enabled = false;
            return;
        }

        ship = hero.transform;

        flames.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }

    private void OnEnable()
    {
        if (ship != null)
            previousPosition = ship.position;
    }

    private void LateUpdate()
    {
        if (ship == null)
            return;

        Vector3 movement = ship.position - previousPosition;
        previousPosition = ship.position;

        bool isMoving = movement.sqrMagnitude > 0.000001f;

        if (isMoving && !flames.isEmitting)
        {
            flames.Play();
        }
        else if (!isMoving && flames.isEmitting)
        {
            flames.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }
    }

    private void OnDisable()
    {
        if (flames != null)
        {
            flames.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }
    }
}