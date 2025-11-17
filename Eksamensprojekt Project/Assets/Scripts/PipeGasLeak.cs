using UnityEngine;
using Alteruna;
using Alteruna.Trinity;

public class PipeGasLeak : Synchronizable
{
    [HideInInspector] public bool isLeaking;
    public float leakRate = 5f;
    public ParticleSystem leakParticles;
    private bool _oldLeaking;

    public override void DisassembleData(Reader reader, byte LOD)
    {
        isLeaking = reader.ReadByte() != 0;
        leakRate = reader.ReadFloat();
        _oldLeaking = isLeaking;
    }

    public override void AssembleData(Writer writer, byte LOD)
    {
        writer.Write((byte)(isLeaking ? 1 : 0));
        writer.Write(leakRate);
    }

    void Update()
    {
        
        if (isLeaking && leakParticles && !leakParticles.isPlaying)
            leakParticles.Play();
        else if (!isLeaking && leakParticles && leakParticles.isPlaying)
            leakParticles.Stop();

        // Sync
        if (isLeaking != _oldLeaking)
        {
            _oldLeaking = isLeaking;
            Commit();
        }
        base.SyncUpdate();

        
        var hull = FindObjectOfType<HullIntegrity>();
        if (hull) hull.isPipeLeaking = isLeaking;
    }
}
