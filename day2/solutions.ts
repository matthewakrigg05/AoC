// Command mapped to coderunner:npx --yes --package=tsx@4.20.6 tsx "d:\AoC\day2\solution.ts"

import * as fs from 'fs';

var text = fs.readFileSync('./day2/inputs/day2_input.txt', 'utf8').trim();

function dist(sequence: string, current: string, target: string) {
    const sequenceLength = sequence.length;
    const currentIndex = sequence.indexOf(current);
    const targetIndex = sequence.indexOf(target);

    const distance = currentIndex === targetIndex
        ? sequenceLength
        : (targetIndex - currentIndex + sequenceLength) % sequenceLength;

    return [distance, target];
}

// Part 1
const sequence: string = 'roygbv';

let totalDistance: number = 0;
var current = sequence[0];

for (const target of text) {    
    const [distance, next] = dist(sequence, current, target)

    totalDistance += distance
    current = next
}

console.log(totalDistance);

// Part 2
const letterCount = new Map<string, number>();
let currentLetter = sequence[0];
totalDistance = 0;

for (const letter of text) {
    letterCount.set(letter, (letterCount.get(letter) ?? 0) + 1);
}

const reversedSequence = sequence.split('').reverse().join('');
const sequence2 = sequence[0] + reversedSequence.slice(0, -1);
const ordered: string[] = [];

for (const letter of sequence2) {
    for (let i = 0; i < (letterCount.get(letter) ?? 0); i++) {
        ordered.push(letter);
    }
}

text = ordered.join('');

for (const target of text) {
    const [distance, next] = dist(sequence, currentLetter, target);
    currentLetter = next;
    totalDistance += distance;
}

console.log(totalDistance);
