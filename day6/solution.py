from collections import defaultdict, deque
from itertools import product
from pathlib import Path

anchors = {1: (47, 30), 2: (29, 59), 3: (56, 35)}
graph = defaultdict(set)

for line in (Path(__file__).parent / "inputs" / "day6_input.txt").read_text().splitlines():
    node, neighbors = line.split("-")
    for neighbor in map(int, neighbors.split(",")):
        graph[int(node)].add(neighbor)
        graph[neighbor].add(int(node))  # Connections are undirected.


def distances(start):
    result = {start: 0}
    queue = deque([start])
    while queue:
        node = queue.popleft()
        for neighbor in graph[node]:
            if neighbor not in result:
                result[neighbor] = result[node] + 1
                queue.append(neighbor)
    return result


# The four degree-2 lights are the corners; their distances locate the center.
corners = [node for node, neighbors in graph.items() if len(neighbors) == 2]
from_corner = {corner: distances(corner) for corner in corners}
span = max(from_corner[a][b] for a in corners for b in corners) // 2
middle = next(
    node for node in graph
    if all(from_corner[corner][node] == span for corner in corners)
)

# Try each grid orientation and keep the one matching the three known coordinates.
coordinates = set()
for origin in corners:
    for x_corner in corners:
        for y_corner in corners:
            if (
                len({origin, x_corner, y_corner}) < 3
                or from_corner[origin][x_corner] != span
                or from_corner[origin][y_corner] != span
                or from_corner[x_corner][y_corner] != 2 * span
            ):
                continue

            def local(node):
                d = from_corner[origin]
                # Corner-distance differences give each light's grid offsets.
                return (
                    (d[node] - from_corner[x_corner][node] + span) // 2,
                    (d[node] - from_corner[y_corner][node] + span) // 2,
                )

            points = {node: local(node) for node in (*anchors, 2026)}
            for axes in ((0, 1), (1, 0)):
                for sx, sy in product((1, -1), repeat=2):
                    def orient(point):
                        return sx * point[axes[0]], sy * point[axes[1]]

                    dx = anchors[1][0] - orient(points[1])[0]
                    dy = anchors[1][1] - orient(points[1])[1]
                    if all(
                        (orient(points[node])[0] + dx, orient(points[node])[1] + dy)
                        == position
                        for node, position in anchors.items()
                    ):
                        x, y = orient(points[2026])
                        coordinates.add((x + dx, y + dy))

print(middle)
print(*coordinates.pop(), sep=",")