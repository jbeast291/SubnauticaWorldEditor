use std::{alloc, hint::black_box, time::Duration};
use criterion::{Criterion, criterion_main, criterion_group};
use opt8tree::Octree;
use terraineditor::VoxelOp;

type Group<'c> = criterion::BenchmarkGroup<'c, criterion::measurement::WallTime>;

criterion_main!(benches);
criterion_group! {
    name = benches;
    config = Criterion::default()
        .warm_up_time(Duration::from_secs(5))
        .measurement_time(Duration::from_secs(10))
        .sample_size(1000)
        .noise_threshold(0.05)
        .significance_level(0.01);
    targets = octree_voxel_op, voxel_op
}

fn octree_voxel_op(c: &mut Criterion) {
    let mut g = c.benchmark_group("octree_voxel_op");

    bench(&mut g, "add_sphere", terraineditor::AddSphere { radius: 5.75 });

    fn bench(g: &mut Group, name: &str, op: impl VoxelOp + Copy) {
        let octree = Octree::EMPTY;
        g.bench_function(name, |b| b.iter(|| {
            black_box(terraineditor::octree_voxel_op(
                black_box(octree),
                black_box([16.0, 16.0, 16.0]),
                black_box(op),
                black_box(alloc::Global),
            ))
        }));
    }
}

fn voxel_op(c: &mut Criterion) {
    let mut g = c.benchmark_group("voxel_op");

    bench(&mut g, "add_sphere", terraineditor::AddSphere { radius: 5.75 });

    fn bench(g: &mut Group, name: &str, op: impl VoxelOp + Copy) {
        let mut grid = bytemuck::zeroed();
        g.bench_function(name, |b| b.iter(|| {
            black_box(terraineditor::__bench::voxel_op(
                black_box(&mut grid),
                black_box([16.0, 16.0, 16.0]),
                black_box(op),
            ))
        }));
    }
}
