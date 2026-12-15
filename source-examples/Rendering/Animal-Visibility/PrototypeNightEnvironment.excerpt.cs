// Original Two Tails excerpts from PrototypeNightEnvironment.cs. See the companion README.

  private void BeforeCamera(ScriptableRenderContext context,Camera camera)
  {
   var follow=camera.GetComponent<PrototypeFollowCamera>();
   var actor=follow!=null&&follow.Target!=null?follow.Target.GetComponent<PrototypeAnimal>():null;
   // Scene View and other unbound cameras show the authored lighting.
   // Applying the animal mask without an actor creates a reveal at world origin.
   if(actor==null && (follow==null || !follow.IsCinematic))return;
   if (restrictVisionToZones && (actor == null || !UsesNightVisionAt(actor.transform.position))) return;
   bool fox=actor!=null&&actor.Species==PrototypeSpecies.Fox;
   bool cinematic=follow!=null&&follow.IsCinematic;
   var cmd=CommandBufferPool.Get("Animal view constants");
   cmd.SetGlobalFloat("_PaintedFoliageSilhouette",actor!=null&&!cinematic&&!DeveloperLights&&!(fox&&FoxNightVision)?1f:0f);
   Vector3 position=actor!=null?actor.transform.position:Vector3.zero;
   float materialFill=fox&&FoxNightVision?foxMaterialFill:ordinaryMaterialFill;
   cmd.SetGlobalVector("_AnimalVision",new Vector4(visibleRadius,fadeWidth,nightBrightness+(DeveloperLights?0:materialFill),DeveloperLights||cinematic||(fox&&FoxNightVision)?1:0));
   cmd.SetGlobalFloat("_AnimalLightFadeWidth",localLightFadeWidth);
   cmd.SetGlobalVector("_AnimalPosition",position);
   cmd.SetGlobalColor("_AnimalNightTint",nightTint);
   cmd.SetGlobalVector("_AnimalFox",new Vector4((cinematic||fox&&FoxNightVision)&&!DeveloperLights?1:0,foxBrightness,foxGamma,DeveloperLights?1:0));
   cmd.SetGlobalFloat("_AnimalVisionEnabled",1);
   cmd.SetGlobalVector("_AnimalMaterialTuning",new Vector4(ordinaryMaterialFill,foxMaterialFill,nightRiverBrightness,0));
   int count=0;
   if (!DeveloperLights && !(fox && FoxNightVision))
   {
    foreach (var barrier in revealBarriers)
    {
     if (count == blockerMatrices.Length) break;
     if (barrier == null || !barrier.enabled || !barrier.gameObject.activeInHierarchy || barrier.isTrigger)
      continue;
     Vector3 size = barrier.size;
     if (size.x <= 0 || size.y <= 0 || size.z <= 0) continue;
     blockerMatrices[count++] = Matrix4x4.Scale(new Vector3(1 / size.x, 1 / size.y, 1 / size.z))
        * Matrix4x4.Translate(-barrier.center) * barrier.transform.worldToLocalMatrix;
    }
   }
   cmd.SetGlobalInt("_AnimalBlockerCount",count);cmd.SetGlobalMatrixArray("_AnimalBlockers",blockerMatrices);
   context.ExecuteCommandBuffer(cmd);CommandBufferPool.Release(cmd);
   bool showSky=actor==null||(fox&&FoxNightVision)||actor.Species==PrototypeSpecies.Monkey;
   camera.clearFlags=useFoxSkybox&&!DeveloperLights&&showSky?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;
   camera.backgroundColor=DeveloperLights?new Color(0.25f,0.35f,0.5f):Color.black;
  }

  private void AfterCamera(ScriptableRenderContext context,Camera camera){var cmd=CommandBufferPool.Get("End animal view");cmd.SetGlobalFloat("_AnimalVisionEnabled",0);cmd.SetGlobalFloat("_PaintedFoliageSilhouette",0);context.ExecuteCommandBuffer(cmd);CommandBufferPool.Release(cmd);}
