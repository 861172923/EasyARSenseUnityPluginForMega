//================================================================================================================================
//
//  Copyright (c) 2020-2025 VisionStar Information Technology (Shanghai) Co., Ltd. All Rights Reserved.
//  EasyAR is the registered trademark or trademark of VisionStar Information Technology (Shanghai) Co., Ltd in China
//  and other countries for the augmented reality technology developed by VisionStar Information Technology (Shanghai) Co., Ltd.
//
//================================================================================================================================

using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine;

namespace EasyAR.Mega.Gltf
{
    public readonly struct MeshResult
    {
        public readonly int meshIndex;
        public readonly int[] primitiveIndices;
        public readonly int[] materialIndices;
        public readonly Mesh mesh;
        public MeshResult(
            int meshIndex,
            int[] primitiveIndices,
            int[] materialIndices,
            Mesh mesh
            )
        {
            this.meshIndex = meshIndex;
            this.primitiveIndices = primitiveIndices;
            this.materialIndices = materialIndices;
            this.mesh = mesh;
        }

#if EASYAR_ENABLE_GLTFAST
        public static implicit operator MeshResult(GLTFast.MeshResult data) => new MeshResult(data.meshIndex, data.primitiveIndices, data.materialIndices, data.mesh);
#endif
    }

    public abstract class DeferAgentDelegate
    {
#if EASYAR_ENABLE_GLTFAST
        private DeferAgent data;

        internal DeferAgent Data => data;
#endif
        public DeferAgentDelegate()
        {
#if EASYAR_ENABLE_GLTFAST
            data = new DeferAgent(this);
#endif
        }

        protected abstract bool ShouldDefer();
        protected abstract bool ShouldDefer(float duration);
        protected abstract Task BreakPoint();
        protected abstract Task BreakPoint(float duration);

#if EASYAR_ENABLE_GLTFAST
        internal class DeferAgent : GLTFast.IDeferAgent
        {
            DeferAgentDelegate agent;

            public DeferAgent(DeferAgentDelegate agent)
            {
                this.agent = agent;
            }

            public bool ShouldDefer() => agent.ShouldDefer();
            public bool ShouldDefer(float duration) => agent.ShouldDefer(duration);
            public Task BreakPoint() => agent.BreakPoint();
            public Task BreakPoint(float duration) => agent.BreakPoint(duration);
        }
#endif
    }


    public abstract class InstantiatorDelegate
    {
#if EASYAR_ENABLE_GLTFAST
        private Instantiator data;

        internal Instantiator Data => data;
#endif

        public InstantiatorDelegate()
        {
#if EASYAR_ENABLE_GLTFAST
            data = new Instantiator(this);
#endif
        }

        protected abstract void CreateNode(uint nodeIndex, uint? parentIndex, Vector3 position, Quaternion rotation, Vector3 scale);
        protected abstract void AddPrimitive(uint nodeIndex, string meshName, MeshResult meshResult, uint[] joints = null, uint? rootJoint = null, float[] morphTargetWeights = null, int primitiveNumeration = 0);
        protected abstract void EndScene(uint[] rootNodeIndices);

#if EASYAR_ENABLE_GLTFAST
        internal class Instantiator : GLTFast.IInstantiator
        {
            InstantiatorDelegate instantiator;

            public Instantiator(InstantiatorDelegate instantiator)
            {
                this.instantiator = instantiator;
            }

            public void BeginScene(string name, uint[] rootNodeIndices) { }
            public void AddAnimation(AnimationClip[] animationClips) { }
            public void CreateNode(uint nodeIndex, uint? parentIndex, Vector3 position, Quaternion rotation, Vector3 scale) => instantiator.CreateNode(nodeIndex, parentIndex, position, rotation, scale);
            public void SetNodeName(uint nodeIndex, string name) { }
            public void AddPrimitive(uint nodeIndex, string meshName, GLTFast.MeshResult meshResult, uint[] joints = null, uint? rootJoint = null, float[] morphTargetWeights = null, int primitiveNumeration = 0) => instantiator.AddPrimitive(nodeIndex, meshName, meshResult, joints, rootJoint, morphTargetWeights, primitiveNumeration);
            public void AddPrimitiveInstanced(uint nodeIndex, string meshName, GLTFast.MeshResult meshResult, uint instanceCount, NativeArray<Vector3>? positions, NativeArray<Quaternion>? rotations, NativeArray<Vector3>? scales, int primitiveNumeration = 0) { }
            public void AddCamera(uint nodeIndex, uint cameraIndex) { }
            public void AddLightPunctual(uint nodeIndex, uint lightIndex) { }
            public void EndScene(uint[] rootNodeIndices) => instantiator.EndScene(rootNodeIndices);
        }
#endif
    }

    public class GltfImportDelegate
    {
#if EASYAR_ENABLE_GLTFAST
        private GLTFast.GltfImport gltfImport;
#endif

        public GltfImportDelegate(DeferAgentDelegate agent)
        {
#if EASYAR_ENABLE_GLTFAST
            gltfImport = new GLTFast.GltfImport(null, agent?.Data);
#endif
        }

        public Task<bool> Load(Uri url, CancellationToken cancellationToken = default)
        {
#if EASYAR_ENABLE_GLTFAST
            return gltfImport.Load(url, null, cancellationToken);
#else
            throw new NotImplementedException();
#endif
        }

        public Task<bool> InstantiateMainSceneAsync(InstantiatorDelegate instantiator, CancellationToken cancellationToken)
        {
#if EASYAR_ENABLE_GLTFAST
            return gltfImport.InstantiateMainSceneAsync(instantiator.Data, cancellationToken);
#else
            throw new NotImplementedException();
#endif
        }

        public Material GetMaterial(int index = 0)
        {
#if EASYAR_ENABLE_GLTFAST
            return gltfImport.GetMaterial(index);
#else
            throw new NotImplementedException();
#endif
        }
    }

    public class GameObjectExportDelegate
    {
#if EASYAR_ENABLE_GLTFAST
        private GLTFast.Export.GameObjectExport gameObjectExport;
#endif
        public GameObjectExportDelegate(DeferAgentDelegate agent, bool binary = true)
        {
#if EASYAR_ENABLE_GLTFAST
            gameObjectExport = new GLTFast.Export.GameObjectExport(new GLTFast.Export.ExportSettings
            {
                Format = binary ? GLTFast.Export.GltfFormat.Binary : GLTFast.Export.GltfFormat.Json,
                Compression = GLTFast.Export.Compression.Uncompressed,
            }, new GLTFast.Export.GameObjectExportSettings
            {
                OnlyActiveInHierarchy = false
            }, null, agent?.Data);
#endif
        }

        public bool AddScene(GameObject[] gameObjects, string name = null)
        {
#if EASYAR_ENABLE_GLTFAST
            return gameObjectExport.AddScene(gameObjects, name);
#else
            throw new NotImplementedException();
#endif
        }
        public Task<bool> SaveToFileAndDispose(string path, CancellationToken cancellationToken = default)
        {
#if EASYAR_ENABLE_GLTFAST
            return gameObjectExport.SaveToFileAndDispose(path, cancellationToken);
#else
            throw new NotImplementedException();
#endif
        }

    }
}
