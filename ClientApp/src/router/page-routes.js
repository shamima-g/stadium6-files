import StartPage from '@/views/StartPage.vue';
import Page1 from '@/views/Page1.vue';
import Page2 from '@/views/Page2.vue';

const pageRoutes = [
	{
	path: '/',
	redirect: '/StartPage'
},
{
	path: '/StartPage',
	component: StartPage,
	meta: { title: 'Start Page' }
},
{
	path: '/Page1',
	component: Page1,
	meta: { title: 'Page 1' }
},
{
	path: '/Page2',
	component: Page2,
	meta: { title: 'Page 2' }
}
];

export default pageRoutes;
