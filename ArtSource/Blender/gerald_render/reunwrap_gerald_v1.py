# Re-unwrap used on Gerald's Tripo model v1 (2026-12-20): one head island cut down the back,
# one back island (spine seam removed), head at 1.5x texel density, repacked. Paths are from that run.
import bpy,bmesh,sys,math
sys.path.insert(0,'/home/user/g2026/ArtSource/Blender/gerald_render')
import gerald_scene as gs
HEAD_SCALE=float(sys.argv[-1]) if sys.argv[-1].replace('.','').isdigit() else 1.5
bpy.ops.wm.read_factory_settings(use_empty=True)
objs=gs.import_model('/tmp/gm/gerald_tripo.glb')
ob=[o for o in objs if o.type=='MESH'][0]
orig_mw=ob.matrix_world.copy()
holder=gs.place_model(objs,'-X',0)
mw=ob.matrix_world.copy()
me=ob.data
bm=bmesh.new(); bm.from_mesh(me)
bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-5)
uvl=bm.loops.layers.uv.active
def is_seam(e):
  if len(e.link_loops)!=2: return True
  l1,l2=e.link_loops
  return (l1[uvl].uv-l2.link_loop_next[uvl].uv).length>1e-5 or (l1.link_loop_next[uvl].uv-l2[uvl].uv).length>1e-5
for e in bm.edges: e.seam=is_seam(e)
# islands
bm.faces.ensure_lookup_table()
isl={}
n=0
for f in bm.faces:
  if f in isl: continue
  st=[f]
  while st:
    x=st.pop()
    if x in isl: continue
    isl[x]=n
    for e in x.edges:
      if not e.seam:
        st.extend(g for g in e.link_faces if g not in isl)
  n+=1
cent={}
for f,i in isl.items():
  c=mw@f.calc_center_median(); s=cent.setdefault(i,[0,0,0,0]); s[0]+=c.x;s[1]+=c.y;s[2]+=c.z;s[3]+=1
cent={i:(s[0]/s[3],s[1]/s[3],s[2]/s[3]) for i,s in cent.items()}
head={i for i,c in cent.items() if c[2]>0.85}
torso={i for i,c in cent.items() if 0.45<c[2]<0.6 and abs(c[1])<0.1}
print('islands',n,'head',head,'torso',torso)
removed=0
for e in bm.edges:
  if not e.seam or len(e.link_faces)!=2: continue
  a,b=(isl[f] for f in e.link_faces)
  if a==b: continue
  x=sum((mw@v.co).x for v in e.verts)/2
  if a in head and b in head and x>=-0.005: e.seam=False; removed+=1
  if a in torso and b in torso and x<0: e.seam=False; removed+=1
print('seams removed',removed)
redo=[f for f in bm.faces if isl[f] in head|torso]
headf=[f for f in bm.faces if isl[f] in head]
bm.faces.index_update()
redo_idx={f.index for f in redo}; head_idx={f.index for f in headf}
bm.to_mesh(me); bm.free()
bpy.context.view_layer.objects.active=ob
for o in bpy.context.selected_objects: o.select_set(False)
ob.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
bm=bmesh.from_edit_mesh(me); bm.faces.ensure_lookup_table()
for f in bm.faces: f.select_set(f.index in redo_idx)
bmesh.update_edit_mesh(me)
bpy.ops.uv.unwrap(method='MINIMUM_STRETCH',margin=0.0)
# even texel density everywhere, then give the head extra
for f in bm.faces: f.select_set(True)
bmesh.update_edit_mesh(me)
bpy.ops.uv.average_islands_scale()
uvl=bm.loops.layers.uv.active
hf=[f for f in bm.faces if f.index in head_idx]
cx=sum(l[uvl].uv.x for f in hf for l in f.loops)/sum(len(f.loops) for f in hf)
cy=sum(l[uvl].uv.y for f in hf for l in f.loops)/sum(len(f.loops) for f in hf)
for f in hf:
  for l in f.loops:
    l[uvl].uv.x=cx+(l[uvl].uv.x-cx)*HEAD_SCALE; l[uvl].uv.y=cy+(l[uvl].uv.y-cy)*HEAD_SCALE
bmesh.update_edit_mesh(me)
bpy.ops.uv.pack_islands(rotate=True,margin=0.004,shape_method='CONCAVE')
bpy.ops.object.mode_set(mode='OBJECT')
# take the model back out of the placement holder so the file matches Tripo's original space
ob.parent=None; ob.matrix_world=orig_mw
bpy.data.objects.remove(holder)
bpy.ops.object.select_all(action='DESELECT'); ob.select_set(True)
bpy.ops.export_scene.gltf(filepath='/tmp/gm/gerald_uv_v2.glb',use_selection=True)
bpy.ops.wm.save_as_mainfile(filepath='/tmp/gm/gerald_uv_v2.blend',compress=True)
print('done')
