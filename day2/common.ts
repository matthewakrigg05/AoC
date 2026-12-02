export default function dist(sequence: string, current: string, target: string) {
    const sequenceLength = sequence.length;
    const currentIndex = sequence.indexOf(current);
    const targetIndex = sequence.indexOf(target);

    const distance = currentIndex === targetIndex
        ? sequenceLength
        : (targetIndex - currentIndex + sequenceLength) % sequenceLength;

    return [distance, target];
}