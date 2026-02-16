import './TopNav.css'
import { Bell } from '../../assets/IconLibrary';
import { Search } from '../../assets/IconLibrary';



export const TopNav = (props: { uniName: string }) => {
    return (
        <>
            <div className='head_cont'>
                <div className='uni_info'>
                    <h1>Looped</h1>
                    <p className='uni_name'>{props.uniName}</p>
                </div>
                <div className='icons'>
                    <div className='bell'>
                        <Bell />
                    </div>
                    <div className='search'>
                        <Search />
                    </div>
                </div>
            </div>
        </>
    );
}