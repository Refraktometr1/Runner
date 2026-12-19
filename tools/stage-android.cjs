'use strict';

const fs = require('node:fs');
const path = require('node:path');

// Unity packs every Resources folder, even when the matching test scripts
// are excluded from a player. Keep vendor samples in the editor project.
function stage(destination) {
  const source = path.resolve(__dirname, '../Runner');
  const inputs = ['Assets', 'Packages', 'ProjectSettings'];
  const extras = path.join(source, 'Assets/Plugins/Zenject/OptionalExtras');
  const omit = new Set(['IntegrationTests', 'SampleGame1 (Beginner)', 'SampleGame2 (Advanced)']);
  const target = path.resolve(destination);
  if (inputs.some(dir => fs.existsSync(path.join(target, dir))))
    throw Error('Use a separate staging folder without existing Unity project inputs.');
  fs.mkdirSync(target, { recursive: true });
  const real = fs.realpathSync(target);
  for (const dir of inputs) {
    const relative = path.relative(fs.realpathSync(path.join(source, dir)), real);
    if (!relative.startsWith('..' + path.sep) && !path.isAbsolute(relative))
      throw Error('Keep the build copy outside the source directories.');
  }
  for (const dir of inputs) {
    fs.cpSync(path.join(source, dir), path.join(real, dir), {
      recursive: true, force: false, errorOnExist: true,
      filter(file) {
        if (path.dirname(file) !== extras) return true;
        return !omit.has(path.basename(file, '.meta'));
      }
    });
  }
  console.log('Android project ready in ' + real);
}

if (require.main === module) {
  if (!process.argv[2]) throw Error('Pass the destination folder for the Android project copy.');
  stage(process.argv[2]);
}
module.exports = { stage };
