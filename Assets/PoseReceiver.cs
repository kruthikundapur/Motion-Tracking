using UnityEngine;
using OscJack;
using System.Collections.Generic;

public class PoseReceiver : MonoBehaviour
{
    public Animator animator;
    public float positionScale = 2.0f;

    private OscServer server;
    private Dictionary<int, Vector3> pts = new Dictionary<int, Vector3>();

    void Start()
    {
        server = new OscServer(8000);
        for (int i = 0; i < 33; i++)
        {
            int idx = i;
            server.MessageDispatcher.AddCallback($"/pose/{i}", (string address, OscDataHandle data) =>
            {
                float x = data.GetElementAsFloat(0);
                float y = data.GetElementAsFloat(1);
                float z = data.GetElementAsFloat(2);
                lock (pts)
                {
                    pts[idx] = new Vector3(x, y, z);
                }
            });
        }
    }

    void Update()
    {
        if (animator == null || pts.Count == 0) return;

        ApplyBone(HumanBodyBones.Head, 0);
        ApplyBone(HumanBodyBones.Neck, 0, true);
        ApplyBone(HumanBodyBones.LeftUpperArm, 11);
        ApplyBone(HumanBodyBones.LeftLowerArm, 13);
        ApplyBone(HumanBodyBones.LeftHand, 15);
        ApplyBone(HumanBodyBones.RightUpperArm, 12);
        ApplyBone(HumanBodyBones.RightLowerArm, 14);
        ApplyBone(HumanBodyBones.RightHand, 16);
        ApplyBone(HumanBodyBones.Spine, 23);
        ApplyBone(HumanBodyBones.Hips, 24);
        ApplyBone(HumanBodyBones.LeftUpperLeg, 23);
        ApplyBone(HumanBodyBones.LeftLowerLeg, 25);
        ApplyBone(HumanBodyBones.LeftFoot, 27);
        ApplyBone(HumanBodyBones.RightUpperLeg, 24);
        ApplyBone(HumanBodyBones.RightLowerLeg, 26);
        ApplyBone(HumanBodyBones.RightFoot, 28);
    }

    void ApplyBone(HumanBodyBones bone, int landmarkIndex, bool neckOffset = false)
    {
        Vector3 p;
        lock (pts)
        {
            if (!pts.TryGetValue(landmarkIndex, out p)) return;
        }

        Transform t = animator.GetBoneTransform(bone);
        if (t == null) return;

        float px = (p.x - 0.5f) * positionScale;
        float py = (p.y - 0.5f) * positionScale;
        float pz = -p.z * positionScale;

        if (neckOffset) py *= 0.6f;

        t.localPosition = Vector3.Lerp(t.localPosition, new Vector3(px, py, pz), 0.6f);
    }

    void OnDestroy()
    {
        server?.Dispose();
    }
}
