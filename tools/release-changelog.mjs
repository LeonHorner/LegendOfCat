import { generateNotes as generateConventionalNotes } from '@semantic-release/release-notes-generator';

// The changelog heading carries a date. Planning and publication may run on
// different UTC days, so both use the date fixed during planning (RELEASE_DATE).
export function releaseDate(env = {}) {
  const date = env.RELEASE_DATE;
  if (date === undefined || date === '') return new Date().toISOString().slice(0, 10);
  if (!/^[0-9]{4}-[0-9]{2}-[0-9]{2}$/.test(date)) throw new Error('Invalid RELEASE_DATE: ' + date);
  return date;
}

// The snapshot remote is local, but published changelog links must target GitHub.
export function generateNotes(config, context) {
  const date = releaseDate(context.env);
  return generateConventionalNotes({ ...config, writerOpts: { ...config.writerOpts, formatDate: () => date } }, {
    ...context,
    options: { ...context.options, repositoryUrl: 'https://github.com/LeonHorner/LegendOfCat.git' }
  });
}
