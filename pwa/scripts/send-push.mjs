// Run only on a trusted server with Google Application Default Credentials.
import { GoogleAuth } from 'google-auth-library';

const [uid, ...words] = process.argv.slice(2);
const body = words.join(' ').trim();
const project = process.env.FIREBASE_PROJECT_ID;
if (!project || !uid || !/^[A-Za-z0-9_-]{1,128}$/.test(uid) || !body || body.length > 200) {
  console.error('Uso: FIREBASE_PROJECT_ID=<proyecto> node scripts/send-push.mjs <uid> <mensaje de hasta 200 caracteres>');
  process.exit(1);
}
const auth = new GoogleAuth({ scopes: ['https://www.googleapis.com/auth/datastore', 'https://www.googleapis.com/auth/firebase.messaging'] });
const client = await auth.getClient();
let pageToken = '';
let sent = 0;
let failed = 0;
do {
  const url = new URL(`https://firestore.googleapis.com/v1/projects/${encodeURIComponent(project)}/databases/(default)/documents/users/${encodeURIComponent(uid)}/pushDevices`);
  url.searchParams.set('pageSize', '100');
  if (pageToken) url.searchParams.set('pageToken', pageToken);
  const result = await client.request({ url: url.toString() });
  const data = result.data;
  for (const document of data.documents ?? []) {
    const token = document.fields?.token?.stringValue;
    if (!token) continue;
    try {
      await client.request({
        url: `https://fcm.googleapis.com/v1/projects/${encodeURIComponent(project)}/messages:send`,
        method: 'POST',
        data: { message: { token, data: { uid, body } } },
      });
      sent++;
    } catch { failed++; }
  }
  pageToken = data.nextPageToken ?? '';
} while (pageToken);
console.log(`Mensajes aceptados por Firebase: ${sent}; fallidos: ${failed}.`);
if (failed) process.exitCode = 1;
