import type { CapacitorConfig } from '@capacitor/cli';

const config: CapacitorConfig = {
  appId: 'com.looped',
  appName: 'looped',
  webDir: 'dist',
  server: {
    // These are used when hot reloading. You must change it to be your LAN IP. See output of vite --host.
    url: 'http://130.85.248.26:5174/',
    cleartext: true,
  },
};

export default config;
