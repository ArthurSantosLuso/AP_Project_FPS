using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

public class WheelBlurFeature : ScriptableRendererFeature
{
    public static bool Active;

    [SerializeField] Shader shader;
    [SerializeField, Range(1, 5)] int iterations = 3;

    Material material;
    BlurPass pass;

    public override void Create()
    {
        Active = false;
        CoreUtils.Destroy(material);
        if (shader != null) material = CoreUtils.CreateEngineMaterial(shader);

        pass = new BlurPass
        {
            renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing,
            requiresIntermediateTexture = true
        };
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data)
    {
        if (!Active || material == null || data.cameraData.cameraType != CameraType.Game) return;
        pass.material = material;
        pass.iterations = iterations;
        renderer.EnqueuePass(pass);
    }

    protected override void Dispose(bool disposing) => CoreUtils.Destroy(material);

    class BlurPass : ScriptableRenderPass
    {
        public Material material;
        public int iterations;

        public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
        {
            var resources = frame.Get<UniversalResourceData>();
            if (resources.isActiveTargetBackBuffer) return;

            TextureHandle source = resources.activeColorTexture;
            TextureDesc desc = graph.GetTextureDesc(source);
            desc.depthBufferBits = DepthBits.None;
            desc.msaaSamples = MSAASamples.None;
            desc.clearBuffer = false;
            desc.filterMode = FilterMode.Bilinear;

            var levels = new TextureHandle[iterations + 1];
            levels[0] = source;
            int width = desc.width, height = desc.height;

            // Downsample
            for (int i = 1; i <= iterations; i++)
            {
                desc.width = Mathf.Max(1, width >> i);
                desc.height = Mathf.Max(1, height >> i);
                desc.name = "_WheelBlur" + i;
                levels[i] = graph.CreateTexture(desc);
                Blit(graph, levels[i - 1], levels[i]);
            }

            // Upsample back to the camera image
            for (int i = iterations; i > 0; i--)
                Blit(graph, levels[i], levels[i - 1]);
        }

        void Blit(RenderGraph graph, TextureHandle from, TextureHandle to)
        {
            var parameters = new RenderGraphUtils.BlitMaterialParameters(from, to, material, 0);
            graph.AddBlitPass(parameters, "Wheel Blur");
        }
    }
}
