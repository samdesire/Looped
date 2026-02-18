import './Layout.css'

import { Outlet } from 'react-router-dom';
import { BottomNav } from '../pages/Home/BottomNav';

export const Layout = () => {
    return (
        <>
            <main>
                <Outlet />
            </main>
            <footer className='btm_nav'>
                <BottomNav />
            </footer>
        </>
    );
}